using System.CommandLine;
using Scaffolder.Services;

namespace Scaffolder.Commands;

public class MicroservicesCommand : Command
{
    public MicroservicesCommand() : base("microservices", "Genere une architecture microservices (services + gateway + broker)")
    {
        var nameOpt = new Option<string>("--name") { Description = "Nom du projet" };
        var servicesOpt = new Option<string>("--services") { Description = "Services separes par des virgules (ex: users,orders,payments)" };
        var gatewayOpt = new Option<string>("--gateway") { Description = "Gateway (none, yarp, nginx)" };
        var brokerOpt = new Option<string>("--broker") { Description = "Broker de messages (none, rabbitmq, kafka)" };
        var dirOpt = new Option<DirectoryInfo?>("--output") { Description = "Dossier de sortie" };

        Add(nameOpt);
        Add(servicesOpt);
        Add(gatewayOpt);
        Add(brokerOpt);
        Add(dirOpt);

        this.SetAction(async (ParseResult pr) => await RunAsync(
            pr.GetValue(nameOpt), pr.GetValue(servicesOpt),
            pr.GetValue(gatewayOpt), pr.GetValue(brokerOpt), pr.GetValue(dirOpt)));
    }

    public static async Task<int> RunAsync(string? name, string? services, string? gateway, string? broker, DirectoryInfo? output)
    {
        if (string.IsNullOrWhiteSpace(name)) name = "ms-app";
        if (string.IsNullOrWhiteSpace(services)) services = "users,orders";
        if (string.IsNullOrWhiteSpace(gateway)) gateway = "yarp";
        if (string.IsNullOrWhiteSpace(broker)) broker = "rabbitmq";

        var baseDir = output?.FullName ?? Directory.GetCurrentDirectory();
        var root = Path.Combine(baseDir, name!);
        Directory.CreateDirectory(root);

        var serviceList = services.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();
        var scaffoldBin = ProcessService.GetScaffoldBinaryPath();

        ConsoleService.ShowLogo();
        Console.WriteLine();
        ConsoleService.Info($"Generation microservices '{name}'");
        Console.WriteLine($"  Services : {string.Join(", ", serviceList)}");
        Console.WriteLine($"  Gateway  : {gateway}");
        Console.WriteLine($"  Broker   : {broker}");
        Console.WriteLine();

        var success = true;

        // Generate each service
        foreach (var svc in serviceList)
        {
            var svcDir = Path.Combine(root, "services", svc);
            Directory.CreateDirectory(svcDir);
            ConsoleService.Info($"Generation du service '{svc}'...");
            var res = await ProcessService.RunAsync(scaffoldBin,
                $"new --template=webapi --name={svc}-service --output={svcDir} --no-git --silent",
                Directory.GetCurrentDirectory());
            if (res.ExitCode == 0)
            {
                // Add inter-service HTTP client helper
                var helperPath = Path.Combine(svcDir, "ServiceClient.cs");
                File.WriteAllText(helperPath, $$"""
                using System.Net.Http;
                using System.Net.Http.Json;

                /// <summary>Client HTTP generique pour appeler un autre service.</summary>
                public class ServiceClient
                {
                    private readonly HttpClient _http;
                    public ServiceClient(HttpClient http) { _http = http; }

                    public async Task<T?> GetAsync<T>(string serviceUrl, string path)
                    {
                        var res = await _http.GetAsync($"{serviceUrl.TrimEnd('/')}/{path.TrimStart('/')}");
                        res.EnsureSuccessStatusCode();
                        return await res.Content.ReadFromJsonAsync<T>();
                    }

                    public async Task<HttpResponseMessage> PostAsync<T>(string serviceUrl, string path, T body)
                    {
                        return await _http.PostAsJsonAsync($"{serviceUrl.TrimEnd('/')}/{path.TrimStart('/')}", body);
                    }
                }
                """);
                ConsoleService.Success($"  Service '{svc}' genere");
            }
            else
            {
                ConsoleService.Error($"  Echec service '{svc}'");
                success = false;
            }
        }

        // Shared contracts project
        var contractsDir = Path.Combine(root, "shared", "Contracts");
        Directory.CreateDirectory(contractsDir);
        File.WriteAllText(Path.Combine(contractsDir, "Contracts.csproj"), """
        <Project Sdk="Microsoft.NET.Sdk">
          <PropertyGroup>
            <TargetFramework>net10.0</TargetFramework>
            <ImplicitUsings>enable</ImplicitUsings>
            <Nullable>enable</Nullable>
          </PropertyGroup>
        </Project>
        """);
        File.WriteAllText(Path.Combine(contractsDir, "Events.cs"), """
        // Evenements partages entre services
        public record OrderCreatedEvent(int OrderId, int UserId, decimal Total);
        public record UserCreatedEvent(int UserId, string Email);
        """);

        // Gateway
        if (gateway != "none")
        {
            var gwDir = Path.Combine(root, "gateway");
            Directory.CreateDirectory(gwDir);
            ConsoleService.Info("Generation du gateway...");
            var gwCompose = gateway == "yarp"
                ? "YARP reverse proxy (configurez appsettings.json)"
                : "Nginx reverse proxy";
            File.WriteAllText(Path.Combine(gwDir, "README.md"), $"# Gateway\n\n{gwCompose}\n");
            ConsoleService.Success("  Gateway genere");
        }

        // Broker docker-compose
        var dockerDir = Path.Combine(root, "docker");
        Directory.CreateDirectory(dockerDir);
        var brokerService = broker switch
        {
            "rabbitmq" => """
  rabbitmq:
    image: rabbitmq:3-management-alpine
    ports:
      - "5672:5672"
      - "15672:15672"
""",
            "kafka" => """
  kafka:
    image: bitnami/kafka:latest
    ports:
      - "9092:9092"
    environment:
      - KAFKA_CFG_NODE_ID=0
      - KAFKA_CFG_PROCESS_ROLES=controller,broker
      - KAFKA_CFG_LISTENERS=PLAINTEXT://:9092
""",
            _ => ""
        };

        var compose = $"""
services:
{brokerService}
  gateway:
    build: ../gateway
    ports:
      - "8080:8080"
    depends_on:
      - rabbitmq
""";
        File.WriteAllText(Path.Combine(dockerDir, "docker-compose.yml"), compose);

        // Root README
        File.WriteAllText(Path.Combine(root, "README.md"), $"""
# {name} — Microservices

Services : {string.Join(", ", serviceList)}
Gateway : {gateway}
Broker : {broker}

## Structure
- `services/` — un dossier par service
- `shared/Contracts/` — evenements et DTOs partages
- `gateway/` — API gateway
- `docker/` — docker-compose

## Demarrage
```bash
docker compose -f docker/docker-compose.yml up -d
```
""");

        Console.WriteLine();
        if (success) ConsoleService.Success($"Architecture microservices '{name}' generee.");
        else ConsoleService.Warning("Generee avec des erreurs.");
        ConsoleService.Info($"  cd {root}");
        return success ? 0 : 1;
    }
}