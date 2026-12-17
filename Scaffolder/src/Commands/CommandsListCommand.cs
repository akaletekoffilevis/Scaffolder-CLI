using System.CommandLine;
using System.Text.Json;
using System.Text.Json.Nodes;
using Scaffolder.Services;

namespace Scaffolder.Commands;

/// <summary>Exporte le catalogue CLI (CliCatalog) en JSON, pour synchroniser la documentation.</summary>
public class CommandsListCommand : Command
{
    public CommandsListCommand() : base("commands", "Affiche toutes les commandes du CLI (catalogue auto)")
    {
        var jsonOpt = new Option<bool>("--json", ["-j"]) { Description = "Sortie JSON (pour scripts/docs)" };
        Add(jsonOpt);
        SetAction(pr => Handle(pr.GetValue(jsonOpt)));
    }

    private static int Handle(bool json)
    {
        var entries = CliCatalog.All;
        if (json)
        {
            var items = new List<JsonNode?>();
            foreach (var e in entries)
            {
                var pars = new List<JsonNode?>();
                foreach (var p in e.Parameters)
                {
                    pars.Add(new JsonObject
                    {
                        ["token"] = p.Token,
                        ["description"] = p.Description,
                        ["isArgument"] = p.IsArgument,
                        ["isFlag"] = p.IsFlag,
                        ["required"] = p.Required,
                        ["multiple"] = p.Multiple,
                        ["default"] = p.Default
                    });
                }
                items.Add(new JsonObject
                {
                    ["path"] = e.Path,
                    ["description"] = e.Description,
                    ["parameters"] = new JsonArray(pars.ToArray())
                });
            }
            Console.WriteLine(JsonSerializer.Serialize<JsonNode>(new JsonArray(items.ToArray()), JsonContext.Default.JsonNode));
            return 0;
        }

        foreach (var e in entries)
            ConsoleService.Info($"{e.Path,-28} {e.Description}");
        return 0;
    }
}