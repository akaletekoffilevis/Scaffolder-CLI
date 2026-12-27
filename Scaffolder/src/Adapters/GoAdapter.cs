using Scaffolder.Services;

namespace Scaffolder.Adapters;

public class GoAdapter : IAdapter
{
    public string Name => "go";
    public string Description => "Projets Go (API, CLI, module)";
    public string[] Languages => ["go", "golang"];
    public string[] SubTemplates => ["go", "api", "cli"];
    public bool IsAvailable => ProcessService.CommandExists("go");

    public async Task<(int ExitCode, string Message)> ScaffoldAsync(
        string name, string outputDir, string subTemplate, string? language)
    {
        Directory.CreateDirectory(outputDir);

        var tpl = string.IsNullOrWhiteSpace(subTemplate) ? "api" : subTemplate.Trim().ToLowerInvariant();

        ConsoleService.Info($"  go mod init {name}");
        Console.WriteLine();

        var result = await ProcessService.RunAsync("go", $"mod init {name}", workingDirectory: outputDir, streamOutput: true);
        if (result.ExitCode != 0)
            return (result.ExitCode, result.Output);

        switch (tpl)
        {
            case "cli":
                await GenerateCli(outputDir, name);
                break;
            case "api":
            default:
                await GenerateApi(outputDir, name);
                break;
        }

        // .gitignore
        File.WriteAllText(Path.Combine(outputDir, ".gitignore"), "bin/\n*.exe\n*.test\n*.out\nvendor/\n");

        // README
        File.WriteAllText(Path.Combine(outputDir, "README.md"), $"# {name}\n\nProjet Go généré par Scaffolder.\n\n## Démarrage\n\n```bash\ngo run .\n```\n");

        return (0, $"Projet Go ({tpl}) créé avec go mod init");
    }

    private static async Task GenerateApi(string outputDir, string name)
    {
        var pkg = SanitizeName(name);

        // main.go
        File.WriteAllText(Path.Combine(outputDir, "main.go"), $$"""
        package main

        import (
            "log"
            "net/http"
            "os"

            "github.com/gorilla/mux"
        )

        func main() {
            r := mux.NewRouter()
            r.HandleFunc("/", HomeHandler).Methods("GET")
            r.HandleFunc("/health", HealthHandler).Methods("GET")

            port := os.Getenv("PORT")
            if port == "" {
                port = "8080"
            }

            log.Printf("Server starting on :%s", port)
            log.Fatal(http.ListenAndServe(":"+port, r))
        }

        func HomeHandler(w http.ResponseWriter, r *http.Request) {
            w.Header().Set("Content-Type", "application/json")
            w.Write([]byte(`{"message": "Welcome to {{name}} API"}`))
        }

        func HealthHandler(w http.ResponseWriter, r *http.Request) {
            w.Header().Set("Content-Type", "application/json")
            w.Write([]byte(`{"status": "ok"}`))
        }
        """);

        // go.mod already created by go mod init
        // Add dependencies
        await ProcessService.RunAsync("go", "get github.com/gorilla/mux", workingDirectory: outputDir, streamOutput: false);

        // Dockerfile
        File.WriteAllText(Path.Combine(outputDir, "Dockerfile"), """
        FROM golang:1.23-alpine AS build
        WORKDIR /app
        COPY go.mod go.sum ./
        RUN go mod download
        COPY . .
        RUN CGO_ENABLED=0 GOOS=linux go build -o /app/server .

        FROM alpine:latest
        RUN apk --no-cache add ca-certificates
        WORKDIR /app
        COPY --from=build /app/server .
        EXPOSE 8080
        CMD ["./server"]
        """);

        await Task.CompletedTask;
    }

    private static async Task GenerateCli(string outputDir, string name)
    {
        File.WriteAllText(Path.Combine(outputDir, "main.go"), $$"""
        package main

        import (
            "flag"
            "fmt"
        )

        func main() {
            name := flag.String("name", "world", "Name to greet")
            flag.Parse()
            fmt.Printf("Hello, %s!\n", *name)
        }
        """);

        await Task.CompletedTask;
    }

    private static string SanitizeName(string value)
    {
        var result = new string(value.Where(c => char.IsLetterOrDigit(c) || c == '_' || c == '-').ToArray());
        return string.IsNullOrEmpty(result) ? "app" : result;
    }
}
