using System.Diagnostics;
using System.IO.Compression;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using Scaffolder.Services;

namespace Scaffolder.Tui;

/// <summary>
/// Lance l'interface terminal OpenTUI embarquée dans le binaire Scaffolder.
/// Le TUI est compilé par Bun en exécutable autonome, compressé en gzip puis
/// intégré comme ressource (un seul fichier à distribuer, aucun runtime externe).
/// Toute action du TUI repasse par le binaire `scaffold` (SCAFFOLD_BIN).
/// </summary>
public static class ScaffolderTui
{
    private static readonly string[] SupportedRids =
    [
        "linux-x64", "linux-musl-x64", "linux-arm64",
        "win-x64", "win-arm64", "osx-x64", "osx-arm64",
        "linux-musl-arm64",
    ];

    internal static string ResolveTuiResourceName(string rid)
    {
        var suffix = rid.StartsWith("win-", StringComparison.Ordinal) ? ".exe.gz" : ".gz";
        return $"Scaffolder.Tui.scaffold-tui-{rid}{suffix}";
    }

    internal static bool IsTuiSupported(string rid) =>
        Array.IndexOf(SupportedRids, rid) >= 0;

    internal static string CurrentRid()
    {
        var rid = RuntimeInformation.RuntimeIdentifier;
        if (!string.IsNullOrEmpty(rid) && rid != "unknown" && rid.Contains('-'))
            return rid;

        var os = OperatingSystem.IsWindows() ? "win" : OperatingSystem.IsMacOS() ? "osx" : "linux";
        var arch = RuntimeInformation.OSArchitecture switch
        {
            Architecture.X86 => "x86",
            Architecture.Arm64 => "arm64",
            _ => "x64",
        };
        return $"{os}-{arch}";
    }

    internal static string ExtractToCache(string rid, string fileName, Func<Stream> openResource)
    {
        var cacheDir = Path.Combine(
            Path.GetTempPath(), "scaffolder-tui", $"{UpdateService.CurrentVersion}-{rid}");
        Directory.CreateDirectory(cacheDir);

        var target = Path.Combine(cacheDir, fileName);
        var marker = target + ".sha256";
        var lockPath = Path.Combine(cacheDir, ".lock");

        using (var gate = AcquireLock(lockPath))
        {
            byte[] hash;
            using (var stream = openResource())
            using (var sha = SHA256.Create())
            {
                hash = sha.ComputeHash(stream);
            }
            var hashHex = Convert.ToHexString(hash);

            if (File.Exists(target) && File.Exists(marker) &&
                string.Equals(File.ReadAllText(marker).Trim(), hashHex, StringComparison.OrdinalIgnoreCase))
                return target;

            var tmpCompressed = target + $".{Environment.ProcessId}.gz.tmp";
            var tmpExtracted = target + $".{Environment.ProcessId}.tmp";
            try
            {
                using (var src = openResource())
                using (var file = new FileStream(tmpCompressed, FileMode.Create, FileAccess.Write, FileShare.None))
                    src.CopyTo(file);

                using (var input = new FileStream(tmpCompressed, FileMode.Open, FileAccess.Read, FileShare.Read))
                using (var gzip = new GZipStream(input, CompressionMode.Decompress))
                using (var output = new FileStream(tmpExtracted, FileMode.Create, FileAccess.Write, FileShare.None))
                    gzip.CopyTo(output);

                if (!OperatingSystem.IsWindows())
                {
                    File.SetUnixFileMode(tmpExtracted,
                        UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute |
                        UnixFileMode.GroupRead | UnixFileMode.OtherRead);
                }

                File.Move(tmpExtracted, target, overwrite: true);
                File.WriteAllText(marker, hashHex);
            }
            finally
            {
                TryDelete(tmpCompressed);
                TryDelete(tmpExtracted);
            }

            return target;
        }
    }

    private static FileStream AcquireLock(string lockPath)
    {
        for (var attempt = 0; ; attempt++)
        {
            try
            {
                return new FileStream(lockPath, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
            }
            catch (IOException) when (attempt < 100)
            {
                Thread.Sleep(50);
            }
        }
    }

    private static void TryDelete(string path)
    {
        try { if (File.Exists(path)) File.Delete(path); } catch { /*best effort*/ }
    }

    public static void Run()
    {
        var rid = CurrentRid();
        if (!IsTuiSupported(rid))
        {
            Console.WriteLine("L'interface TUI n'est pas disponible sur cette architecture (" + rid + ").");
            Console.WriteLine("Utilise `scaffold --help` ou `scaffold commands` pour voir toutes les commandes.");
            return;
        }

        var resource = ResolveTuiResourceName(rid);
        var assembly = Assembly.GetExecutingAssembly();
        if (assembly.GetManifestResourceInfo(resource) is null)
        {
            Console.WriteLine("Interface TUI embarquée introuvable (" + resource + ").");
            Console.WriteLine("Utilise `scaffold --help` pour voir toutes les commandes.");
            return;
        }

        var exe = ExtractToCache(rid, rid.StartsWith("win-", StringComparison.Ordinal)
            ? "scaffold-tui.exe" : "scaffold-tui",
            () => assembly.GetManifestResourceStream(resource)
                  ?? throw new InvalidOperationException("Ressource TUI inaccessible : " + resource));

        var psi = new ProcessStartInfo(exe)
        {
            UseShellExecute = false,
            WorkingDirectory = Directory.GetCurrentDirectory(),
        };
        psi.Environment["SCAFFOLD_BIN"] = Environment.ProcessPath ?? "scaffold";
        psi.Environment["SCAFFOLDER_THEME"] =
            ConfigService.Get(ConfigService.Keys.Theme) ?? "dark";
        psi.Environment["SCAFFOLDER_CWD"] = Directory.GetCurrentDirectory();

        using var process = Process.Start(psi)
            ?? throw new InvalidOperationException("Impossible de lancer l'interface TUI.");
        process.WaitForExit();
        if (process.ExitCode != 0)
            Environment.ExitCode = process.ExitCode;
    }
}
