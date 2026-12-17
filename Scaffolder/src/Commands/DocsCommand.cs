using System.CommandLine;
using Scaffolder.Services;

namespace Scaffolder.Commands;

public class DocsCommand : Command
{
    public DocsCommand() : base("docs", "Genere de la documentation (API, README, wiki)")
    {
        var apiCmd = new Command("api", "Genere une documentation API (Markdown) depuis le code");
        apiCmd.SetAction(_ => HandleApi());

        var openapiCmd = new Command("openapi", "Genere un squelette OpenAPI/Swagger (openapi.yaml)");
        openapiCmd.SetAction(_ => HandleOpenApi());

        var readmeCmd = new Command("readme", "Genere un README.md squelette");
        readmeCmd.SetAction(_ => HandleReadme());

        var wikiCmd = new Command("wiki", "Genere un wiki technique (dossier docs/)");
        wikiCmd.SetAction(_ => HandleWiki());

        Add(apiCmd);
        Add(openapiCmd);
        Add(readmeCmd);
        Add(wikiCmd);

        SetAction(_ =>
        {
            ConsoleService.Info("Sous-commandes : api, readme");
            return 0;
        });
    }

    private static int HandleApi()
    {
        var cwd = Directory.GetCurrentDirectory();
        var outPath = Path.Combine(cwd, "API.md");

        var sb = new System.Text.StringBuilder();
        sb.AppendLine("# Documentation API");
        sb.AppendLine();
        sb.AppendLine("Generee automatiquement par Scaffolder.");
        sb.AppendLine();

        // Scan controllers / route files
        var files = Directory.GetFiles(cwd, "*Controller*.cs", SearchOption.AllDirectories)
            .Concat(Directory.GetFiles(cwd, "*.controller.ts", SearchOption.AllDirectories))
            .Concat(Directory.GetFiles(cwd, "routes*.js", SearchOption.AllDirectories))
            .ToList();

        if (files.Count == 0)
        {
            sb.AppendLine("Aucun controleur detecte. Ajoute des fichiers *Controller*.cs ou routes.");
        }
        else
        {
            foreach (var f in files)
            {
                sb.AppendLine($"## {Path.GetFileName(f)}");
                sb.AppendLine();
                sb.AppendLine("```");
                sb.AppendLine(File.ReadAllText(f));
                sb.AppendLine("```");
                sb.AppendLine();
            }
        }

        File.WriteAllText(outPath, sb.ToString());
        ConsoleService.Success($"Documentation API generee : {outPath}");
        return 0;
    }

    private static int HandleOpenApi()
    {
        var cwd = Directory.GetCurrentDirectory();
        var outPath = Path.Combine(cwd, "openapi.yaml");
        var name = Path.GetFileName(cwd);
        var content = $"""
openapi: 3.0.0
info:
  title: {name} API
  version: 1.0.0
paths:
  /health:
    get:
      summary: Health check
      responses:
        '200':
          description: OK
""";
        File.WriteAllText(outPath, content);
        ConsoleService.Success($"Squelette OpenAPI genere : {outPath}");
        return 0;
    }

    private static int HandleWiki()
    {
        var cwd = Directory.GetCurrentDirectory();
        var docsDir = Path.Combine(cwd, "docs");
        Directory.CreateDirectory(docsDir);

        var pages = new Dictionary<string, string>
        {
            ["index.md"] = "# Wiki technique\n\nGenere par Scaffolder.\n",
            ["architecture.md"] = "# Architecture\n\nDecrivez l'architecture ici.\n",
            ["api.md"] = "# API\n\nEndpoints et exemples.\n",
            ["deployment.md"] = "# Deploiement\n\nEtapes de deploiement.\n",
        };

        foreach (var (name, content) in pages)
            File.WriteAllText(Path.Combine(docsDir, name), content);

        ConsoleService.Success($"Wiki genere dans {docsDir}/");
        return 0;
    }

    private static int HandleReadme()
    {
        var cwd = Directory.GetCurrentDirectory();
        var outPath = Path.Combine(cwd, "README.md");
        if (File.Exists(outPath))
        {
            ConsoleService.Warning("README.md existe deja. Supprime-le pour regenerer.");
            return 1;
        }

        var name = Path.GetFileName(cwd);
        var content = $"""
# {name}

## Description
TODO: decris ton projet.

## Installation
```bash
# TODO
```

## Usage
```bash
# TODO
```

## License
MIT
""";
        File.WriteAllText(outPath, content);
        ConsoleService.Success($"README.md genere : {outPath}");
        return 0;
    }
}