using System.Reflection;
using System.Text;

namespace WebServer;

internal static class EmbeddedSite
{
    public static async Task<string> GetHtmlAsync()
    {
        var assembly = Assembly.GetExecutingAssembly();
        const string resourceName = "WebServer.wwwroot.index.html";
        using var stream = assembly.GetManifestResourceStream(resourceName)
            ?? throw new InvalidOperationException("Ресурс index.html не найден в сборке");
        using var reader = new StreamReader(stream, Encoding.UTF8);
        return await reader.ReadToEndAsync();
    }
}