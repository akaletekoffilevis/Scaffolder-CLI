using System.IO.Compression;
using Scaffolder.Tui;

namespace Scaffolder.Tests;

public class TuiLauncherTests
{
    [Theory]
    [InlineData("win-x64", "Scaffolder.Tui.scaffold-tui-win-x64.exe.gz")]
    [InlineData("linux-x64", "Scaffolder.Tui.scaffold-tui-linux-x64.gz")]
    [InlineData("osx-arm64", "Scaffolder.Tui.scaffold-tui-osx-arm64.gz")]
    public void ResolveTuiResourceName_matches_embedded_name(string rid, string expected)
    {
        Assert.Equal(expected, ScaffolderTui.ResolveTuiResourceName(rid));
    }

    [Theory]
    [InlineData("win-x86", false)]
    [InlineData("win-arm64", true)]
    [InlineData("linux-musl-x64", true)]
    [InlineData("linux-arm64", true)]
    [InlineData("osx-x64", true)]
    public void IsTuiSupported_excludes_win_x86(string rid, bool expected)
    {
        Assert.Equal(expected, ScaffolderTui.IsTuiSupported(rid));
    }

    [Fact]
    public void ExtractToCache_is_idempotent_and_atomic()
    {
        var rid = "test-" + Guid.NewGuid().ToString("N")[..8];
        var payload = new byte[] { 1, 2, 3, 4, 5 };
        var gz = Compress(payload);
        var path1 = ScaffolderTui.ExtractToCache(rid, "scaffold-tui", () => new MemoryStream(gz));
        var path2 = ScaffolderTui.ExtractToCache(rid, "scaffold-tui", () => new MemoryStream(gz));

        Assert.Equal(path1, path2);
        Assert.Equal(payload, File.ReadAllBytes(path1));
    }

    [Fact]
    public void EmbeddedTuiResource_when_present_decompresses_to_executable()
    {
        var rid = ScaffolderTui.CurrentRid();
        var resource = ScaffolderTui.ResolveTuiResourceName(rid);
        var stream = typeof(ScaffolderTui).Assembly.GetManifestResourceStream(resource);
        if (stream is null) return; // Ressource intégrée uniquement après scripts/build-tui.*

        using (stream)
        {
            var exe = ScaffolderTui.ExtractToCache(rid,
                rid.StartsWith("win-") ? "scaffold-tui.exe" : "scaffold-tui",
                () => typeof(ScaffolderTui).Assembly.GetManifestResourceStream(resource)!);
            var bytes = File.ReadAllBytes(exe);
            Assert.True(bytes.Length > 1000);
            if (rid.StartsWith("win-"))
                Assert.Equal((byte)'M', bytes[0]);
        }
    }

    private static byte[] Compress(byte[] data)
    {
        using var ms = new MemoryStream();
        using (var gz = new GZipStream(ms, CompressionLevel.Optimal, leaveOpen: true))
            gz.Write(data);
        return ms.ToArray();
    }
}
