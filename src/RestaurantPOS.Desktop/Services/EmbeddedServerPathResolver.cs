using System.IO;

namespace RestaurantPOS.Desktop.Services;

internal static class EmbeddedServerPathResolver
{
    public const string CloudAssembly = "RestaurantPOS.CloudApi";
    public const string BranchAssembly = "RestaurantPOS.BranchApi";

    public static string? ResolveExecutable(string assemblyName)
    {
        var baseDir = AppContext.BaseDirectory;
        var subFolder = assemblyName switch
        {
            CloudAssembly => "cloud",
            BranchAssembly => "branch",
            _ => string.Empty,
        };

        var candidates = new List<string>
        {
            Path.Combine(baseDir, "servers", subFolder, $"{assemblyName}.exe"),
            Path.Combine(baseDir, "servers", $"{assemblyName}.exe"),
            Path.Combine(baseDir, $"{assemblyName}.exe"),
        };

        var directory = new DirectoryInfo(baseDir);
        for (var depth = 0; depth < 10 && directory is not null; depth++, directory = directory.Parent)
        {
            var projectRoot = directory.FullName;
            foreach (var configuration in new[] { "Release", "Debug" })
            {
                foreach (var tfm in new[] { "net10.0", "net10.0\\win-x64" })
                {
                    candidates.Add(Path.Combine(
                        projectRoot,
                        "src",
                        assemblyName,
                        "bin",
                        configuration,
                        tfm,
                        $"{assemblyName}.exe"));
                }
            }
        }

        return candidates.FirstOrDefault(File.Exists);
    }
}