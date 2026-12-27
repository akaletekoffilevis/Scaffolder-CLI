using Scaffolder.Services;

namespace Scaffolder.Tests;

public class IntegrationTests
{
    private static string ScaffoldBin
    {
        get
        {
            // Cherche le binaire scaffold dans le dossier de build du CLI.
            var testDir = AppContext.BaseDirectory;
            var candidates = new[]
            {
                Path.Combine(testDir, "..", "..", "..", "Scaffolder", "bin", "Debug", "net10.0", "scaffold.exe"),
                Path.Combine(testDir, "..", "..", "..", "Scaffolder", "bin", "Release", "net10.0", "scaffold.exe"),
                Path.Combine(testDir, "scaffold.exe"),
            };
            foreach (var c in candidates)
            {
                var full = Path.GetFullPath(c);
                if (File.Exists(full)) return full;
            }
            return ProcessService.GetScaffoldBinaryPath();
        }
    }

    [Theory]
    [InlineData("commands --json")]
    [InlineData("list --json")]
    [InlineData("doctor")]
    [InlineData("version")]
    [InlineData("stats")]
    [InlineData("project architecture")]
    [InlineData("template outdated")]
    [InlineData("microservices --help")]
    [InlineData("docs --help")]
    [InlineData("desktop --help")]
    [InlineData("vscode --help")]
    [InlineData("registry --help")]
    [InlineData("plugin --help")]
    [InlineData("completion --help")]
    public async Task Command_DoesNotCrash(string args)
    {
        var result = await ProcessService.RunAsync(ScaffoldBin, args, Environment.CurrentDirectory);
        // We accept 0 or 1 (some commands need args); crash is exit code < 0 or 127
        Assert.True(result.ExitCode >= 0 && result.ExitCode != 127,
            $"Command '{args}' crashed or binary not found: exit={result.ExitCode} output={result.Output}");
    }

    [Fact]
    public async Task CommandsJson_IsValid()
    {
        var result = await ProcessService.RunAsync(ScaffoldBin, "commands --json", Environment.CurrentDirectory);
        Assert.Equal(0, result.ExitCode);
        var doc = System.Text.Json.JsonDocument.Parse(result.Output);
        Assert.True(doc.RootElement.GetArrayLength() > 0);
    }

    [Fact]
    public async Task ListJson_IsValid()
    {
        var result = await ProcessService.RunAsync(ScaffoldBin, "list --json", Environment.CurrentDirectory);
        Assert.Equal(0, result.ExitCode);
        var doc = System.Text.Json.JsonDocument.Parse(result.Output);
        Assert.True(doc.RootElement.GetArrayLength() > 0);
    }
}
