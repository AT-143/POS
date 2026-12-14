using System.Diagnostics;
using System.IO;
using System.Text.Json;
using Microsoft.Extensions.Logging;

namespace RestaurantPOS.Desktop.Services;

/// <summary>Tracks embedded API child PIDs so they can be stopped when POS closes (even after a crash).</summary>
internal static class EmbeddedServerProcessRegistry
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private static string RegistryPath =>
        Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "RestaurantPOS",
            "servers",
            "embedded-api-pids.json");

    internal sealed record Snapshot(int? CloudPid, int? BranchPid);

    public static void Save(int? cloudPid, int? branchPid)
    {
        var dir = Path.GetDirectoryName(RegistryPath)!;
        Directory.CreateDirectory(dir);
        var json = JsonSerializer.Serialize(new Snapshot(cloudPid, branchPid), JsonOptions);
        File.WriteAllText(RegistryPath, json);
    }

    public static void Clear()
    {
        try
        {
            if (File.Exists(RegistryPath))
            {
                File.Delete(RegistryPath);
            }
        }
        catch
        {
            // ignore cleanup errors
        }
    }

    public static void StopRegisteredProcesses(ILogger logger)
    {
        if (!File.Exists(RegistryPath))
        {
            return;
        }

        Snapshot? snapshot;
        try
        {
            snapshot = JsonSerializer.Deserialize<Snapshot>(File.ReadAllText(RegistryPath), JsonOptions);
        }
        catch
        {
            snapshot = null;
        }

        if (snapshot is null)
        {
            Clear();
            return;
        }

        StopPid(snapshot.CloudPid, "cloud", logger);
        StopPid(snapshot.BranchPid, "branch", logger);
        Clear();
    }

    private static void StopPid(int? pid, string name, ILogger logger)
    {
        if (pid is null or <= 0)
        {
            return;
        }

        try
        {
            var process = Process.GetProcessById(pid.Value);
            if (process.HasExited)
            {
                return;
            }

            logger.LogInformation("Stopping embedded {Name} API (PID {Pid}).", name, pid.Value);
            process.Kill(entireProcessTree: true);
            process.WaitForExit(5000);
        }
        catch (ArgumentException)
        {
            // process already gone
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Could not stop embedded {Name} API (PID {Pid}).", name, pid);
        }
    }
}