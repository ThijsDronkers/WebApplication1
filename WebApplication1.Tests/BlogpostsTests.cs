using System.Net;
using System.Net.Http.Json;

namespace WebApplication1.Tests;

public class BlogpostsTests : IClassFixture<TestApiFactory>
{
    private readonly TestApiFactory _factory;

    public BlogpostsTests(TestApiFactory factory) => _factory = factory;

    [Fact]
    public async Task GetAll_ZonderInloggen_Geeft200()
    {
        // Arrange
        HttpClient client = _factory.CreateApiClient();
        // Act
        HttpResponseMessage response = await client.GetAsync("/api/blogposts");
        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetById_BestaandId_Geeft200()
    {
        // Arrange
        HttpClient client = await _factory.CreateClientAsRoleAsync("Editor");
        int id = await CreateBlogpostAsync(client);
        // Act
        HttpResponseMessage response = await client.GetAsync($"/api/blogposts/{id}");
        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetById_OnbekendId_Geeft404()
    {
        // Arrange
        HttpClient client = _factory.CreateApiClient();
        // Act
        HttpResponseMessage response = await client.GetAsync("/api/blogposts/999999");
        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Post_ZonderInloggen_Geeft401()
    {
        // Arrange
        HttpClient client = _factory.CreateApiClient();
        // Act
        HttpResponseMessage response = await client.PostAsJsonAsync("/api/blogposts", TestData.Blogpost);
        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Put_ZonderInloggen_Geeft401()
    {
        // Arrange
        HttpClient client = _factory.CreateApiClient();
        // Act
        HttpResponseMessage response = await client.PutAsJsonAsync("/api/blogposts/1", TestData.Blogpost);
        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Delete_ZonderInloggen_Geeft401()
    {
        // Arrange
        HttpClient client = _factory.CreateApiClient();
        // Act
        HttpResponseMessage response = await client.DeleteAsync("/api/blogposts/1");
        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Post_AlsGast_Geeft403()
    {
        // Arrange
        HttpClient client = await _factory.CreateClientAsRoleAsync("Gast");
        // Act
        HttpResponseMessage response = await client.PostAsJsonAsync("/api/blogposts", TestData.Blogpost);
        // Assert
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Put_AlsGast_Geeft403()
    {
        // Arrange
        HttpClient client = await _factory.CreateClientAsRoleAsync("Gast");
        // Act
        HttpResponseMessage response = await client.PutAsJsonAsync("/api/blogposts/1", TestData.Blogpost);
        // Assert
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Delete_AlsGast_Geeft403()
    {
        // Arrange
        HttpClient client = await _factory.CreateClientAsRoleAsync("Gast");
        // Act
        HttpResponseMessage response = await client.DeleteAsync("/api/blogposts/1");
        // Assert
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Post_AlsEditor_Geeft201_EnBlogpostBestaat()
    {
        // Arrange
        HttpClient client = await _factory.CreateClientAsRoleAsync("Editor");
        // Act
        HttpResponseMessage response = await client.PostAsJsonAsync("/api/blogposts", TestData.Blogpost);
        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        int id = await TestData.GetIdAsync(response);
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync($"/api/blogposts/{id}")).StatusCode);
    }

    [Fact]
    public async Task Put_AlsEditor_Geeft204_EnBlogpostIsAangepast()
    {
        // Arrange
        HttpClient client = await _factory.CreateClientAsRoleAsync("Editor");
        int id = await CreateBlogpostAsync(client);
        var changed = new { Titel = "Aangepast", Inhoud = "Nieuwe inhoud", PublicatieDatum = DateTime.UtcNow };
        // Act
        HttpResponseMessage response = await client.PutAsJsonAsync($"/api/blogposts/{id}", changed);
        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Contains("Aangepast", await (await client.GetAsync($"/api/blogposts/{id}")).Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Delete_AlsEditor_Geeft204_EnBlogpostIsWeg()
    {
        // Arrange
        HttpClient client = await _factory.CreateClientAsRoleAsync("Editor");
        int id = await CreateBlogpostAsync(client);
        // Act
        HttpResponseMessage response = await client.DeleteAsync($"/api/blogposts/{id}");
        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync($"/api/blogposts/{id}")).StatusCode);
    }

    [Fact]
    public async Task Post_AlsAdmin_Geeft201()
    {
        // Arrange
        HttpClient client = await _factory.CreateClientAsRoleAsync("Admin");
        // Act
        HttpResponseMessage response = await client.PostAsJsonAsync("/api/blogposts", TestData.Blogpost);
        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task Put_AlsAdmin_Geeft204()
    {
        // Arrange
        HttpClient client = await _factory.CreateClientAsRoleAsync("Admin");
        int id = await CreateBlogpostAsync(client);
        // Act
        HttpResponseMessage response = await client.PutAsJsonAsync($"/api/blogposts/{id}", TestData.Blogpost);
        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    [Fact]
    public async Task Delete_AlsAdmin_Geeft204()
    {
        // Arrange
        HttpClient client = await _factory.CreateClientAsRoleAsync("Admin");
        int id = await CreateBlogpostAsync(client);
        // Act
        HttpResponseMessage response = await client.DeleteAsync($"/api/blogposts/{id}");
        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    [Fact]
    public async Task Put_OnbekendId_Geeft404()
    {
        // Arrange
        HttpClient client = await _factory.CreateClientAsRoleAsync("Editor");
        // Act
        HttpResponseMessage response = await client.PutAsJsonAsync("/api/blogposts/999999", TestData.Blogpost);
        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Delete_OnbekendId_Geeft404()
    {
        // Arrange
        HttpClient client = await _factory.CreateClientAsRoleAsync("Editor");
        // Act
        HttpResponseMessage response = await client.DeleteAsync("/api/blogposts/999999");
        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Post_OngeldigeInvoer_Geeft400()
    {
        // Arrange
        HttpClient client = await _factory.CreateClientAsRoleAsync("Editor");
        using StringContent invalidJson = new StringContent("{ dit is geen json }");
        invalidJson.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/json");
        // Act
        HttpResponseMessage response = await client.PostAsync("/api/blogposts", invalidJson);
        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    private static async Task<int> CreateBlogpostAsync(HttpClient client)
    {
        HttpResponseMessage response = await client.PostAsJsonAsync("/api/blogposts", TestData.Blogpost);
        response.EnsureSuccessStatusCode();
        return await TestData.GetIdAsync(response);
    }
}
