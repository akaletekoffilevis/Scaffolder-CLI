using System.CommandLine;
using System.Net;
using System.Diagnostics;
using Scaffolder.Services;

namespace Scaffolder.Commands;

/// <summary>Ouvre la documentation locale (HTML/CSS/JS) dans le navigateur.</summary>
public class DocCommand : Command
{
    public DocCommand() : base("doc", "Ouvre la documentation locale dans le navigateur")
    {
        var portOpt = new Option<int>("--port") { Description = "Port du serveur local (defaut : 0 = auto)" };
        Add(portOpt);
        SetAction(async (ParseResult pr) => await HandleAsync(pr.GetValue(portOpt)));
    }

    private static async Task<int> HandleAsync(int port)
    {
        var docsDir = FindDocsDir();
        if (docsDir == null)
        {
            ConsoleService.Info("Documentation locale introuvable. Ouverture de la documentation en ligne...");
            OpenBrowser("https://scaffolder-cli.vercel.app");
            return 0;
        }

        if (port <= 0) port = 0;
        var listener = new HttpListener();
        var prefix = $"http://localhost:{(port == 0 ? 0 : port)}/";
        // Find a free port if 0
        if (port == 0)
        {
            var tcp = new System.Net.Sockets.TcpListener(IPAddress.Loopback, 0);
            tcp.Start();
            port = ((IPEndPoint)tcp.LocalEndpoint).Port;
            tcp.Stop();
        }
        prefix = $"http://localhost:{port}/";
        listener.Prefixes.Add(prefix);
        try { listener.Start(); }
        catch (Exception ex)
        {
            ConsoleService.Error($"Impossible de demarrer le serveur : {ex.Message}");
            OpenBrowser("https://scaffolder-cli.vercel.app");
            return 1;
        }

        ConsoleService.Success($"Documentation servie sur {prefix}");
        OpenBrowser(prefix);

        // Serve until Ctrl+C
        var cts = new CancellationTokenSource();
        Console.CancelKeyPress += (_, e) => { e.Cancel = true; cts.Cancel(); };
        try
        {
            while (!cts.Token.IsCancellationRequested)
            {
                var ctx = await listener.GetContextAsync();
                _ = Task.Run(() => Serve(ctx, docsDir));
            }
        }
        catch (HttpListenerException) { /* stopped */ }
        finally { listener.Stop(); }
        return 0;
    }

    private static void Serve(HttpListenerContext ctx, string docsDir)
    {
        var path = ctx.Request.Url?.AbsolutePath ?? "/";
        if (path == "/") path = "/index.html";
        var file = Path.Combine(docsDir, path.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
        if (!File.Exists(file))
        {
            ctx.Response.StatusCode = 404;
            ctx.Response.Close();
            return;
        }
        var bytes = File.ReadAllBytes(file);
        var ext = Path.GetExtension(file).ToLowerInvariant();
        ctx.Response.ContentType = ext switch
        {
            ".html" => "text/html; charset=utf-8",
            ".css" => "text/css",
            ".js" => "application/javascript",
            ".svg" => "image/svg+xml",
            ".png" => "image/png",
            ".jpg" or ".jpeg" => "image/jpeg",
            ".json" => "application/json",
            ".woff2" => "font/woff2",
            _ => "application/octet-stream"
        };
        ctx.Response.OutputStream.Write(bytes);
        ctx.Response.Close();
    }

    private static string? FindDocsDir()
    {
        var binDir = AppContext.BaseDirectory;
        var candidates = new[]
        {
            Path.Combine(binDir, "wwwroot"),
            Path.Combine(binDir, "docs"),
            Path.Combine(Directory.GetCurrentDirectory(), "wwwroot"),
            Path.Combine(Directory.GetCurrentDirectory(), "docs"),
        };
        foreach (var c in candidates)
            if (File.Exists(Path.Combine(c, "index.html"))) return c;
        return null;
    }

    private static void OpenBrowser(string url)
    {
        try
        {
            if (OperatingSystem.IsWindows())
                Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
            else if (OperatingSystem.IsMacOS())
                Process.Start("open", url);
            else
                Process.Start("xdg-open", url);
        }
        catch { /* ignore */ }
    }
}
