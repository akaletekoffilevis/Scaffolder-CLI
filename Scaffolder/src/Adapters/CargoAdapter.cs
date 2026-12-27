using Scaffolder.Services;

namespace Scaffolder.Adapters;

public class CargoAdapter : IAdapter
{
    public string Name => "cargo";
    public string Description => "Projets Rust (binary, library, web, cli)";
    public string[] Languages => ["rust"];
    public string[] SubTemplates => ["rust", "bin", "lib", "cli", "web"];
    public bool IsAvailable => ProcessService.CommandExists("cargo");

    public async Task<(int ExitCode, string Message)> ScaffoldAsync(
        string name, string outputDir, string subTemplate, string? language)
    {
        var tpl = subTemplate switch
        {
            "lib" or "cargo-lib" => "--lib",
            _ => "--bin"
        };

        ConsoleService.Info($"  cargo init {name} {tpl}");
        Console.WriteLine();

        Directory.CreateDirectory(outputDir);

        var result = await ProcessService.RunAsync(
            "cargo",
            $"init --name {name} {tpl}",
            workingDirectory: outputDir,
            streamOutput: true
        );

        if (result.ExitCode != 0)
            return (result.ExitCode, result.Output);

        // Post-generation enhancements
        PostGenerateEnhancements(outputDir, name, subTemplate);

        return (0, $"Projet Rust créé avec cargo init");
    }

    private static void PostGenerateEnhancements(string outputDir, string name, string subTemplate)
    {
        // .gitignore
        var gitignore = Path.Combine(outputDir, ".gitignore");
        if (!File.Exists(gitignore))
            File.WriteAllText(gitignore, "target/\nCargo.lock\n");

        // README
        var readme = Path.Combine(outputDir, "README.md");
        if (!File.Exists(readme))
            File.WriteAllText(readme, $"# {name}\n\nProjet Rust généré par Scaffolder.\n\n## Démarrage\n\n```bash\ncargo run\n```\n");

        // Dockerfile
        var dockerfile = Path.Combine(outputDir, "Dockerfile");
        if (!File.Exists(dockerfile))
        {
            File.WriteAllText(dockerfile, """
            FROM rust:1.83-alpine AS build
            WORKDIR /app
            COPY . .
            RUN cargo build --release

            FROM alpine:latest
            RUN apk --no-cache add ca-certificates
            WORKDIR /app
            COPY --from=build /app/target/release/app .
            CMD ["./app"]
            """);
        }

        // Enrich main.rs for bin projects
        var mainRs = Path.Combine(outputDir, "src", "main.rs");
        if (File.Exists(mainRs) && subTemplate is not "lib" and not "cargo-lib")
        {
            File.WriteAllText(mainRs, $$"""
            use std::env;

            fn main() {
                let args: Vec<String> = env::args().collect();
                if args.len() > 1 {
                    println!("Hello, {}!", args[1]);
                } else {
                    println!("Hello, world!");
                }
            }
            """);
        }

        ConsoleService.Debug("Projet Rust enrichi (gitignore, README, Dockerfile).");
    }
}
