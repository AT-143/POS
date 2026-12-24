using System.Diagnostics;
using System.IO;
using System.Net.Http.Json;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RestaurantPOS.Contracts.Health;
using RestaurantPOS.Application.Hosting;
using RestaurantPOS.Desktop.Configuration;

namespace RestaurantPOS.Desktop.Services;

/// <summary>
/// Starts local branch and cloud API processes without showing a console window.
/// </summary>
public sealed class EmbeddedServerLauncherHostedService(
    IOptions<DesktopOptions> options,
    ILogger<EmbeddedServerLauncherHostedService> logger) : IHostedService, IAsyncDisposable
{
    private readonly DesktopOptions _options = options.Value;
    private Process? _cloudProcess;
    private Process? _branchProcess;
    private bool _startedCloud;
    private bool _startedBranch;

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        if (!_options.AutoStartEmbeddedServers)
        {
            logger.LogInformation("Embedded API auto-start is disabled.");
            return;
        }

        EmbeddedServerProcessRegistry.StopRegisteredProcesses(logger);

        var dataDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "RestaurantPOS",
            "servers");
        Directory.CreateDirectory(dataDir);

        var cloudDb = Path.Combine(dataDir, "cloud.db");
        var branchDb = Path.Combine(dataDir, "branch.db");

        var cloudTask = EnsureServerAsync(
            _options.CloudApiBaseUrl,
            EmbeddedServerPathResolver.CloudAssembly,
            cloudDb,
            useEmbeddedSqlite: false,
            cancellationToken);
        var branchTask = EnsureServerAsync(
            _options.BranchApiBaseUrl,
            EmbeddedServerPathResolver.BranchAssembly,
            branchDb,
            useEmbeddedSqlite: true,
            cancellationToken);

        var results = await Task.WhenAll(cloudTask, branchTask).ConfigureAwait(false);
        (_cloudProcess, _startedCloud) = results[0];
        (_branchProcess, _startedBranch) = results[1];
        PersistProcessRegistry();

        _ = Task.Run(() => WaitForEmbeddedWarmupAsync(_cloudProcess, _startedCloud, _options.CloudApiBaseUrl,
            _branchProcess, _startedBranch, _options.BranchApiBaseUrl));
    }

    private async Task WaitForEmbeddedWarmupAsync(
        Process? cloudProcess,
        bool startedCloud,
        string cloudUrl,
        Process? branchProcess,
        bool startedBranch,
        string branchUrl)
    {
        if (startedCloud && cloudProcess is { HasExited: false })
        {
            await WaitForHealthyAsync(cloudUrl, cloudProcess, TimeSpan.FromSeconds(90), CancellationToken.None)
                .ConfigureAwait(false);
        }

        if (startedBranch && branchProcess is { HasExited: false })
        {
            await WaitForHealthyAsync(branchUrl, branchProcess, TimeSpan.FromSeconds(90), CancellationToken.None)
                .ConfigureAwait(false);
        }
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        StopEmbeddedServers();
        return Task.CompletedTask;
    }

    public async ValueTask DisposeAsync()
    {
        await StopAsync(CancellationToken.None).ConfigureAwait(false);
        _branchProcess?.Dispose();
        _cloudProcess?.Dispose();
    }

    private void PersistProcessRegistry()
    {
        int? cloudPid = _startedCloud && _cloudProcess is { HasExited: false } ? _cloudProcess.Id : null;
        int? branchPid = _startedBranch && _branchProcess is { HasExited: false } ? _branchProcess.Id : null;
        if (cloudPid is null && branchPid is null)
        {
            EmbeddedServerProcessRegistry.Clear();
            return;
        }

        EmbeddedServerProcessRegistry.Save(cloudPid, branchPid);
    }

    private void StopEmbeddedServers()
    {
        StopIfStarted(_branchProcess, _startedBranch, "branch");
        StopIfStarted(_cloudProcess, _startedCloud, "cloud");
        EmbeddedServerProcessRegistry.Clear();
    }

    private async Task<(Process? Process, bool StartedByDesktop)> EnsureServerAsync(
        string baseUrl,
        string assemblyName,
        string sqlitePath,
        bool useEmbeddedSqlite,
        CancellationToken cancellationToken)
    {
        if (await IsHealthyAsync(baseUrl, cancellationToken).ConfigureAwait(false))
        {
            logger.LogInformation("{Assembly} already running at {Url}.", assemblyName, baseUrl);
            return (null, false);
        }

        var executable = EmbeddedServerPathResolver.ResolveExecutable(assemblyName);
        if (executable is null)
        {
            logger.LogWarning(
                "Could not find {Assembly}.exe — build APIs or run publish-desktop-bundle.ps1. POS continues in offline/sample mode.",
                assemblyName);
            return (null, false);
        }

        var urls = baseUrl.TrimEnd('/');
        var workDir = Path.GetDirectoryName(executable)!;

        try
        {
            var logPath = Path.Combine(GetLogDirectory(), $"{assemblyName}.log");
            var process = StartHiddenApiProcess(
                executable,
                workDir,
                urls,
                sqlitePath,
                logPath,
                useEmbeddedSqlite,
                embeddedCloudUsesSqlite: !useEmbeddedSqlite && _options.EmbeddedCloudUsesSqlite);
            logger.LogInformation("Started {Assembly} at {Url} (hidden). Log: {LogPath}", assemblyName, urls, logPath);

            return (process, true);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Failed to start {Assembly}.", assemblyName);
            return (null, false);
        }
    }

    private static Process StartHiddenApiProcess(
        string executable,
        string workDir,
        string urls,
        string sqlitePath,
        string logPath,
        bool useEmbeddedSqlite,
        bool embeddedCloudUsesSqlite)
    {
        File.WriteAllText(logPath, $"[{DateTimeOffset.UtcNow:u}] Starting {executable}{Environment.NewLine}");

        if (!useEmbeddedSqlite && !embeddedCloudUsesSqlite && NeonEnvFileLoader.ShouldLoadNeonEnvFile)
        {
            NeonEnvFileLoader.TryApplyProcessEnvironment(AppContext.BaseDirectory);
        }

        var startInfo = new ProcessStartInfo
        {
            FileName = executable,
            WorkingDirectory = workDir,
            UseShellExecute = false,
            CreateNoWindow = true,
            WindowStyle = ProcessWindowStyle.Hidden,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
        };

        startInfo.Environment["ASPNETCORE_ENVIRONMENT"] = "Development";
        startInfo.Environment["DOTNET_ENVIRONMENT"] = "Development";
        startInfo.Environment["ASPNETCORE_URLS"] = LanApiBinding.ToListenUrl(urls);
        if (useEmbeddedSqlite || embeddedCloudUsesSqlite)
        {
            var overrideDb = Environment.GetEnvironmentVariable("Testing__SqliteDatabasePath");
            startInfo.Environment["Testing__SqliteDatabasePath"] =
                string.IsNullOrWhiteSpace(overrideDb) ? sqlitePath : overrideDb;
            startInfo.Environment["RESTAURANTPOS_EMBEDDED"] = "1";
            startInfo.Environment["RESTAURANTPOS_LOCAL_DATABASE_ONLY"] = "1";
        }
        else
        {
            startInfo.Environment.Remove("Testing__SqliteDatabasePath");
        }

        if (!useEmbeddedSqlite && !embeddedCloudUsesSqlite && NeonEnvFileLoader.ShouldLoadNeonEnvFile)
        {
            CopyNeonEnvironmentTo(startInfo.Environment);
        }
        else if (!useEmbeddedSqlite && !embeddedCloudUsesSqlite)
        {
            startInfo.Environment["RESTAURANTPOS_LOCAL_DATABASE_ONLY"] = "1";
            startInfo.Environment["RESTAURANTPOS_EMBEDDED"] = "1";
            var cloudDatabase = Environment.GetEnvironmentVariable("ConnectionStrings__CloudDatabase");
            if (!string.IsNullOrWhiteSpace(cloudDatabase))
            {
                startInfo.Environment["ConnectionStrings__CloudDatabase"] = cloudDatabase;
            }
        }

        var process = Process.Start(startInfo);
        if (process is null)
        {
            throw new InvalidOperationException($"Unable to start {executable}.");
        }

        process.OutputDataReceived += (_, args) => AppendLogLine(logPath, args.Data);
        process.ErrorDataReceived += (_, args) => AppendLogLine(logPath, args.Data);
        process.BeginOutputReadLine();
        process.BeginErrorReadLine();

        return process;
    }

    private static void CopyNeonEnvironmentTo(IDictionary<string, string?> target)
    {
        ReadOnlySpan<string> keys =
        [
            "DATABASE_URL",
            "DATABASE_URL_UNPOOLED",
            "ConnectionStrings__CloudDatabase",
            "RESTAURANTPOS_SEED_ADMIN_EMAIL",
            "RESTAURANTPOS_SEED_ADMIN_PASSWORD",
            "RESTAURANTPOS_SEED_ADMIN_NAME",
            "RESTAURANTPOS_SEED_ORG_NAME",
            "RestaurantPOS__CloudSeed__AdminEmail",
            "RestaurantPOS__CloudSeed__AdminPassword",
            "RestaurantPOS__CloudSeed__AdminDisplayName",
            "RestaurantPOS__CloudSeed__OrganizationName",
        ];

        foreach (var key in keys)
        {
            var value = Environment.GetEnvironmentVariable(key);
            if (!string.IsNullOrWhiteSpace(value))
            {
                target[key] = value;
            }
        }
    }

    private static string GetLogDirectory()
    {
        var logDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "RestaurantPOS",
            "logs");
        Directory.CreateDirectory(logDir);
        return logDir;
    }

    private static void AppendLogLine(string logPath, string? line)
    {
        if (string.IsNullOrEmpty(line))
        {
            return;
        }

        try
        {
            File.AppendAllText(logPath, line + Environment.NewLine);
        }
        catch
        {
            // ignore log write errors
        }
    }

    private static async Task<bool> IsHealthyAsync(string baseUrl, CancellationToken cancellationToken)
    {
        try
        {
            using var client = new HttpClient { BaseAddress = new Uri(baseUrl), Timeout = TimeSpan.FromSeconds(2) };
            var health = await client.GetFromJsonAsync<HealthResponse>("/health", cancellationToken).ConfigureAwait(false);
            return health?.Status == "Healthy";
        }
        catch
        {
            return false;
        }
    }

    private static async Task<bool> WaitForHealthyAsync(
        string baseUrl,
        Process process,
        TimeSpan timeout,
        CancellationToken cancellationToken)
    {
        var deadline = DateTimeOffset.UtcNow + timeout;
        while (DateTimeOffset.UtcNow < deadline)
        {
            if (process.HasExited)
            {
                return false;
            }

            if (await IsHealthyAsync(baseUrl, cancellationToken).ConfigureAwait(false))
            {
                return true;
            }

            await Task.Delay(500, cancellationToken).ConfigureAwait(false);
        }

        return false;
    }

    private void StopIfStarted(Process? process, bool startedByUs, string name)
    {
        if (!startedByUs || process is null || process.HasExited)
        {
            return;
        }

        try
        {
            if (!process.HasExited)
            {
                process.Kill(entireProcessTree: true);
                process.WaitForExit(8000);
            }

            logger.LogInformation("Stopped embedded {Name} API process.", name);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Failed to stop embedded {Name} API process.", name);
        }
    }
}