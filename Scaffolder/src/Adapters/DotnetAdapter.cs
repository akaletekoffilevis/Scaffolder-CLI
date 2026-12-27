using System.Text;
using Scaffolder.Services;

namespace Scaffolder.Adapters;

public class DotnetAdapter : IAdapter
{
    private static readonly string[] TemplateNames = ["console", "webapi", "blazor", "maui", "classlib"];

    public string Name => "dotnet";
    public string Description => "Projets .NET (console, webapi, blazor, maui, classlib)";
    public string[] Languages => ["c#", "f#"];
    public string[] SubTemplates => TemplateNames;
    public bool IsAvailable => ProcessService.CommandExists("dotnet");

    public async Task<(int ExitCode, string Message)> ScaffoldAsync(
        string name, string outputDir, string subTemplate, string? language)
    {
        var tpl = string.IsNullOrWhiteSpace(subTemplate) ? "console" : subTemplate.Trim().ToLowerInvariant();

        if (!TemplateNames.Contains(tpl))
            return (2, $"Template .NET inconnu : {tpl}. Valeurs possibles : {string.Join(", ", TemplateNames)}");

        if (!ProcessService.CommandExists("dotnet"))
            return (127, "Le SDK .NET n'est pas installe (https://dotnet.microsoft.com/download).");

        var args = new List<string> { "new", tpl, "--name", name, "--output", outputDir };

        // F# n'est disponible que pour certains templates.
        var lang = (language ?? "").Trim().ToLowerInvariant();
        if (lang is "f#" or "fsharp" && tpl is "console" or "classlib")
        {
            args.Add("--language");
            args.Add("F#");
        }

        // Framework cible optionnel (ex: net10.0).
        var framework = ConfigService.Get(ConfigService.Keys.Framework);
        if (!string.IsNullOrWhiteSpace(framework) && framework.StartsWith("net", StringComparison.OrdinalIgnoreCase))
        {
            args.Add("--framework");
            args.Add(framework);
        }

        ConsoleService.Info($"  dotnet {string.Join(' ', args)}");
        Console.WriteLine();

        var result = await ProcessService.RunResultAsync("dotnet", args, streamOutput: true);

        if (!result.Success)
            return (result.ExitCode, result.Output);

        PostGenerateEnhancements(outputDir, tpl, name);
        return (0, $"Projet .NET {tpl} créé avec dotnet new");
    }

    private static void PostGenerateEnhancements(string outputDir, string template, string name)
    {
        var author = ConfigService.Get(ConfigService.Keys.Author) ?? "";
        var company = ConfigService.Get(ConfigService.Keys.Company) ?? "";

        if (!string.IsNullOrWhiteSpace(author) || !string.IsNullOrWhiteSpace(company))
            PatchProjectFile(outputDir, author, company);

        if (template is "webapi" or "blazor")
            AddLogging(outputDir);

        // Force le framework cible a net10.0 (evite net11.0 si le SDK 11 est installe).
        ForceTargetFramework(outputDir, "net10.0");
        RemoveOpenApiPackage(outputDir);

        if (template is "webapi")
            AddWebApiStructure(outputDir, name);

        AddGitignore(outputDir);
        AddDockerSupport(outputDir, name, template);
        AddTestProject(outputDir, name, template);

        if (template is "webapi" or "blazor")
            AddSolutionIfMissing(outputDir, name);
    }

    private static void PatchProjectFile(string outputDir, string author, string company)
    {
        var csproj = Directory.GetFiles(outputDir, "*.csproj", SearchOption.TopDirectoryOnly).FirstOrDefault();
        if (csproj == null) return;

        var content = File.ReadAllText(csproj);
        var insertions = new List<string>();

        if (!string.IsNullOrWhiteSpace(author) && !content.Contains("<Authors>"))
            insertions.Add($"    <Authors>{author}</Authors>");
        if (!string.IsNullOrWhiteSpace(company) && !content.Contains("<Company>"))
            insertions.Add($"    <Company>{company}</Company>");

        if (insertions.Count == 0) return;

        var index = content.IndexOf("<PropertyGroup>", StringComparison.Ordinal);
        if (index < 0) return;

        var insertAt = index + "<PropertyGroup>".Length;
        content = content.Insert(insertAt, "\n" + string.Join("\n", insertions));
        File.WriteAllText(csproj, content);
        ConsoleService.Debug("Fichier .csproj enrichi avec auteur/entreprise.");
    }

    private static void AddLogging(string outputDir)
    {
        var programCs = Path.Combine(outputDir, "Program.cs");
        if (!File.Exists(programCs)) return;

        var content = File.ReadAllText(programCs);
        if (content.Contains("AddConsole", StringComparison.Ordinal)) return;

        const string marker = "var builder = WebApplication.CreateBuilder(args);";
        if (!content.Contains(marker, StringComparison.Ordinal)) return;

        content = content.Replace(marker, marker + "\n\nbuilder.Logging.ClearProviders();\nbuilder.Logging.AddConsole();");
        File.WriteAllText(programCs, content);
        ConsoleService.Debug("Logging configure dans Program.cs.");
    }

    private static void AddWebApiStructure(string outputDir, string name)
    {
        // Crée la structure Controllers / Services / Models / DTOs.
        var dirs = new[] { "Controllers", "Services", "Models", "DTOs" };
        foreach (var d in dirs)
            Directory.CreateDirectory(Path.Combine(outputDir, d));

        // Sample model
        var modelPath = Path.Combine(outputDir, "Models", "Item.cs");
        if (!File.Exists(modelPath))
        {
            File.WriteAllText(modelPath, $$"""
            namespace {{SanitizeNamespace(name)}}.Models;

            public class Item
            {
                public int Id { get; set; }
                public string Name { get; set; } = string.Empty;
                public string Description { get; set; } = string.Empty;
                public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
            }
            """);
        }

        // Sample DTO
        var dtoPath = Path.Combine(outputDir, "DTOs", "ItemDto.cs");
        if (!File.Exists(dtoPath))
        {
            File.WriteAllText(dtoPath, $$"""
            namespace {{SanitizeNamespace(name)}}.DTOs;

            public record ItemDto(int Id, string Name, string Description, DateTime CreatedAt);
            """);
        }

        // Sample service interface + implementation
        var svcInterfacePath = Path.Combine(outputDir, "Services", "IItemService.cs");
        if (!File.Exists(svcInterfacePath))
        {
            File.WriteAllText(svcInterfacePath, $$"""
            using {{SanitizeNamespace(name)}}.Models;

            namespace {{SanitizeNamespace(name)}}.Services;

            public interface IItemService
            {
                Task<IEnumerable<Item>> GetAllAsync();
                Task<Item?> GetByIdAsync(int id);
                Task<Item> CreateAsync(Item item);
                Task<bool> DeleteAsync(int id);
            }
            """);
        }

        var svcPath = Path.Combine(outputDir, "Services", "ItemService.cs");
        if (!File.Exists(svcPath))
        {
            File.WriteAllText(svcPath, $$"""
            using {{SanitizeNamespace(name)}}.Models;

            namespace {{SanitizeNamespace(name)}}.Services;

            public class ItemService : IItemService
            {
                private readonly List<Item> _items = new();
                private int _nextId = 1;

                public Task<IEnumerable<Item>> GetAllAsync() =>
                    Task.FromResult<IEnumerable<Item>>(_items);

                public Task<Item?> GetByIdAsync(int id) =>
                    Task.FromResult(_items.FirstOrDefault(i => i.Id == id));

                public Task<Item> CreateAsync(Item item)
                {
                    item.Id = _nextId++;
                    item.CreatedAt = DateTime.UtcNow;
                    _items.Add(item);
                    return Task.FromResult(item);
                }

                public Task<bool> DeleteAsync(int id)
                {
                    var item = _items.FirstOrDefault(i => i.Id == id);
                    if (item == null) return Task.FromResult(false);
                    _items.Remove(item);
                    return Task.FromResult(true);
                }
            }
            """);
        }

        // Sample controller
        var ctrlPath = Path.Combine(outputDir, "Controllers", "ItemsController.cs");
        if (!File.Exists(ctrlPath))
        {
            File.WriteAllText(ctrlPath, $$"""
            using Microsoft.AspNetCore.Mvc;
            using {{SanitizeNamespace(name)}}.DTOs;
            using {{SanitizeNamespace(name)}}.Models;
            using {{SanitizeNamespace(name)}}.Services;

            namespace {{SanitizeNamespace(name)}}.Controllers;

            [ApiController]
            [Route("api/[controller]")]
            public class ItemsController : ControllerBase
            {
                private readonly IItemService _service;

                public ItemsController(IItemService service) => _service = service;

                [HttpGet]
                public async Task<ActionResult<IEnumerable<ItemDto>>> GetAll()
                {
                    var items = await _service.GetAllAsync();
                    return Ok(items.Select(i => new ItemDto(i.Id, i.Name, i.Description, i.CreatedAt)));
                }

                [HttpGet("{id}")]
                public async Task<ActionResult<ItemDto>> GetById(int id)
                {
                    var item = await _service.GetByIdAsync(id);
                    if (item == null) return NotFound();
                    return Ok(new ItemDto(item.Id, item.Name, item.Description, item.CreatedAt));
                }

                [HttpPost]
                public async Task<ActionResult<ItemDto>> Create(Item item)
                {
                    var created = await _service.CreateAsync(item);
                    return CreatedAtAction(nameof(GetById), new { id = created.Id },
                        new ItemDto(created.Id, created.Name, created.Description, created.CreatedAt));
                }

                [HttpDelete("{id}")]
                public async Task<IActionResult> Delete(int id)
                {
                    var deleted = await _service.DeleteAsync(id);
                    return deleted ? NoContent() : NotFound();
                }
            }
            """);
        }

        // Register services in Program.cs
        var programCs = Path.Combine(outputDir, "Program.cs");
        if (File.Exists(programCs))
        {
            var content = File.ReadAllText(programCs);
            if (!content.Contains("IItemService"))
            {
                // Ajoute les using nécessaires en haut du fichier.
                if (!content.Contains("using " + SanitizeNamespace(name) + ".Services;", StringComparison.Ordinal))
                {
                    content = $"using {SanitizeNamespace(name)}.Services;\nusing {SanitizeNamespace(name)}.Controllers;\n" + content;
                }
                content = content.Replace(
                    "builder.Services.AddOpenApi();",
                    "builder.Services.AddScoped<IItemService, ItemService>();\nbuilder.Services.AddControllers();");
                content = content.Replace(
                    "app.MapOpenApi();",
                    "app.MapControllers();");
                File.WriteAllText(programCs, content);
            }
        }

        ConsoleService.Debug("Structure webapi (Controllers/Services/Models/DTOs) generee.");
    }

    private static void AddGitignore(string outputDir)
    {
        var path = Path.Combine(outputDir, ".gitignore");
        if (File.Exists(path)) return;

        File.WriteAllText(path,
            "bin/\nobj/\n.vs/\n*.user\n*.suo\n*.userosscache\nTestResults/\n[Dd]ebug/\n[Rr]elease/\n");
    }

    private static void AddDockerSupport(string outputDir, string name, string template)
    {
        // Les bibliotheques et Maui n'ont pas de sens en conteneur.
        if (template is "classlib" or "maui") return;

        var dockerFile = Path.Combine(outputDir, "Dockerfile");
        if (File.Exists(dockerFile)) return;

        var sdkVersion = GetSdkVersion();
        var projectName = FindProjectFileName(outputDir) ?? $"{name}.csproj";
        var assemblyName = Path.GetFileNameWithoutExtension(projectName);
        var isWeb = template is "webapi" or "blazor";

        var sb = new StringBuilder();
        sb.AppendLine($"FROM mcr.microsoft.com/dotnet/sdk:{sdkVersion} AS build");
        sb.AppendLine("WORKDIR /src");
        sb.AppendLine($"COPY [\"{projectName}\", \"./\"]");
        sb.AppendLine("RUN dotnet restore");
        sb.AppendLine();
        sb.AppendLine("COPY . .");
        sb.AppendLine("RUN dotnet publish -c Release -o /app/publish /p:UseAppHost=false");
        sb.AppendLine();

        if (isWeb)
        {
            sb.AppendLine($"FROM mcr.microsoft.com/dotnet/aspnet:{sdkVersion} AS final");
            sb.AppendLine("WORKDIR /app");
            sb.AppendLine("EXPOSE 8080");
            sb.AppendLine("ENV ASPNETCORE_URLS=http://+:8080");
        }
        else
        {
            // Application console : l'image runtime suffit (pas besoin d'ASP.NET).
            sb.AppendLine($"FROM mcr.microsoft.com/dotnet/runtime:{sdkVersion} AS final");
            sb.AppendLine("WORKDIR /app");
        }

        sb.AppendLine("COPY --from=build /app/publish .");
        sb.AppendLine($"ENTRYPOINT [\"dotnet\", \"{assemblyName}.dll\"]");

        File.WriteAllText(dockerFile, sb.ToString());

        var dockerignore = Path.Combine(outputDir, ".dockerignore");
        if (!File.Exists(dockerignore))
        {
            File.WriteAllText(dockerignore,
                "**/bin/\n**/obj/\n**/node_modules/\n**/.vs/\n**/*.user\n**/*.suo\n.git/\n.github/\n");
        }

        ConsoleService.Debug("Dockerfile et .dockerignore generes.");
    }

    private static string? FindProjectFileName(string outputDir) =>
        Directory.GetFiles(outputDir, "*.csproj", SearchOption.TopDirectoryOnly)
            .Select(Path.GetFileName)
            .FirstOrDefault();

    private static void AddTestProject(string outputDir, string name, string template)
    {
        if (template is "console" or "maui" or "classlib") return;

        var projectFile = FindProjectFileName(outputDir);
        if (projectFile == null) return;

        var testDir = Path.Combine(outputDir, $"{name}.Tests");
        if (Directory.Exists(testDir)) return;

        Directory.CreateDirectory(testDir);

        var csprojContent = $"""
            <Project Sdk="Microsoft.NET.Sdk">

              <PropertyGroup>
                <TargetFramework>{GetTargetFramework(outputDir)}</TargetFramework>
                <ImplicitUsings>enable</ImplicitUsings>
                <Nullable>enable</Nullable>
                <IsPackable>false</IsPackable>
                <IsTestProject>true</IsTestProject>
              </PropertyGroup>

              <ItemGroup>
                <PackageReference Include="Microsoft.NET.Test.Sdk" Version="17.12.0" />
                <PackageReference Include="xunit" Version="2.9.2" />
                <PackageReference Include="xunit.runner.visualstudio" Version="2.8.2" />
              </ItemGroup>

              <ItemGroup>
                <ProjectReference Include="..\{projectFile}" />
              </ItemGroup>

            </Project>
            """;

        File.WriteAllText(Path.Combine(testDir, $"{name}.Tests.csproj"), csprojContent);

        var testContent = $$"""
            using Xunit;

            namespace {{SanitizeNamespace(name)}}.Tests;

            public class BasicTests
            {
                [Fact]
                public void Should_Work()
                {
                    // TODO: remplacer par un vrai test
                    Assert.True(true);
                }
            }
            """;

        File.WriteAllText(Path.Combine(testDir, "BasicTests.cs"), testContent);
        ConsoleService.Debug($"Projet de tests {name}.Tests cree.");
    }

    private static void AddSolutionIfMissing(string outputDir, string name)
    {
        var sln = Path.Combine(outputDir, $"{name}.sln");
        if (File.Exists(sln)) return;

        var result = ProcessService
            .RunResultAsync("dotnet", ["new", "sln", "-n", name, "-o", outputDir])
            .GetAwaiter().GetResult();

        if (!result.Success) return;

        var projects = Directory.GetFiles(outputDir, "*.csproj", SearchOption.AllDirectories);
        foreach (var project in projects)
        {
            ProcessService.RunResultAsync("dotnet", ["sln", sln, "add", project]).GetAwaiter().GetResult();
        }

        ConsoleService.Debug("Solution .sln generee.");
    }

    private static void RemoveOpenApiPackage(string outputDir)
    {
        foreach (var csproj in Directory.GetFiles(outputDir, "*.csproj", SearchOption.TopDirectoryOnly))
        {
            var content = File.ReadAllText(csproj);
            content = System.Text.RegularExpressions.Regex.Replace(
                content, @"<PackageReference Include=""Microsoft\.AspNetCore\.OpenApi""[^/]*/>", "");
            File.WriteAllText(csproj, content);
        }
    }

    private static void ForceTargetFramework(string outputDir, string framework)
    {
        foreach (var csproj in Directory.GetFiles(outputDir, "*.csproj", SearchOption.TopDirectoryOnly))
        {
            var content = File.ReadAllText(csproj);
            content = System.Text.RegularExpressions.Regex.Replace(
                content, @"<TargetFramework>[^<]+</TargetFramework>", $"<TargetFramework>{framework}</TargetFramework>");
            // Exclut les fichiers du projet de tests du build principal (SDK inclut **/*.cs par defaut).
            if (!content.Contains("<Compile Remove=", StringComparison.Ordinal))
            {
                content = content.Replace(
                    "</PropertyGroup>",
                    "</PropertyGroup>\n  <ItemGroup>\n    <Compile Remove=\"**\\Tests\\**\\*.cs\" />\n    <Compile Remove=\"**\\*.Tests\\**\\*.cs\" />\n  </ItemGroup>");
            }
            File.WriteAllText(csproj, content);
        }
    }

    private static string GetTargetFramework(string outputDir)
    {
        var csproj = Directory.GetFiles(outputDir, "*.csproj", SearchOption.TopDirectoryOnly).FirstOrDefault();
        if (csproj != null)
        {
            var content = File.ReadAllText(csproj);
            var match = System.Text.RegularExpressions.Regex.Match(content, @"<TargetFramework>([^<]+)</TargetFramework>");
            if (match.Success) return match.Groups[1].Value;
        }
        return "net10.0";
    }

    private static string SanitizeNamespace(string value)
    {
        var builder = new StringBuilder(value.Length);
        foreach (var c in value)
        {
            if (char.IsLetterOrDigit(c) || c == '_' || c == '.')
                builder.Append(c);
            else
                builder.Append('_');
        }

        var result = builder.ToString();
        return string.IsNullOrEmpty(result) || char.IsDigit(result[0]) ? "_" + result : result;
    }

    private static string GetSdkVersion()
    {
        try
        {
            var result = ProcessService.RunResultAsync("dotnet", ["--version"])
                .GetAwaiter().GetResult();

            var version = result.StandardOutput.Trim();
            var parts = version.Split('.');

            if (parts.Length >= 2 && int.TryParse(parts[0], out var major) && int.TryParse(parts[1], out var minor))
            {
                // Les images ne sont pas publiees pour chaque version de SDK : on utilise la version majeure/mineure.
                return $"{major}.{minor}";
            }

            return "10.0";
        }
        catch
        {
            return "10.0";
        }
    }
}
