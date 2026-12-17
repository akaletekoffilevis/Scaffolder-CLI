using System.CommandLine;
using Scaffolder.Services;

namespace Scaffolder.Commands;

public class DesktopCommand : Command
{
    public DesktopCommand() : base("desktop", "Lance l'interface graphique desktop (Tauri) si disponible")
    {
        SetAction(_ => Handle());
    }

    private static int Handle()
    {
        var desktopBin = OperatingSystem.IsWindows() ? "scaffolder-desktop.exe" : "scaffolder-desktop";
        if (ProcessService.CommandExists(desktopBin))
        {
            ProcessService.RunAsync(desktopBin, "", Environment.CurrentDirectory);
            ConsoleService.Success("Interface desktop lancee.");
            return 0;
        }

        ConsoleService.Warning("L'interface desktop n'est pas installee.");
        ConsoleService.Info("Pour la construire :");
        ConsoleService.Info("  cd desktop");
        ConsoleService.Info("  npm install");
        ConsoleService.Info("  npm run tauri build");
        ConsoleService.Info("Voir desktop/README.md");
        return 1;
    }
}