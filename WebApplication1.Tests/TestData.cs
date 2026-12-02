using System.Text.Json;

namespace WebApplication1.Tests;

public static class TestData
{
    public static object Project => new
    {
        Titel = "Testproject",
        Beschrijving = "Beschrijving",
        Categorie = "Web",
        GitHubUrl = "https://github.com/test/project",
        Datum = DateTime.UtcNow
    };

    public static object Blogpost => new
    {
        Titel = "Testblogpost",
        Inhoud = "Inhoud van de blogpost",
        PublicatieDatum = DateTime.UtcNow
    };

    public static async Task<int> GetIdAsync(HttpResponseMessage response)
    {
        using JsonDocument document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        return document.RootElement.GetProperty("id").GetInt32();
    }
}
