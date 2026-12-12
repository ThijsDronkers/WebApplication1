using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using WebApplication1.Dtos;

namespace WebApplication1.Tests;

public class AuthTests : IClassFixture<TestApiFactory>
{
    private readonly HttpClient _client;
    private readonly TestApiFactory _factory;

    public AuthTests(TestApiFactory factory)
    {
        _factory = factory;
        _client = factory.CreateApiClient();
    }

    [Fact]
    public async Task Register_GeldigeInvoer_Geeft200()
    {
        // Arrange
        RegisterDto body = NieuweGebruiker();

        // Act
        HttpResponseMessage response = await _client.PostAsJsonAsync("/api/auth/register", body);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Register_BestaandEmail_Geeft400()
    {
        // Arrange
        RegisterDto body = NieuweGebruiker();
        await _client.PostAsJsonAsync("/api/auth/register", body);

        // Act
        HttpResponseMessage response = await _client.PostAsJsonAsync("/api/auth/register", body);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Register_ZwakWachtwoord_Geeft400()
    {
        // Arrange
        RegisterDto body = NieuweGebruiker("abc");

        // Act
        HttpResponseMessage response = await _client.PostAsJsonAsync("/api/auth/register", body);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Login_GoedWachtwoord_Geeft200()
    {
        // Arrange
        RegisterDto registerBody = NieuweGebruiker();
        await _client.PostAsJsonAsync("/api/auth/register", registerBody);
        LoginDto loginBody = new LoginDto
        {
            Email = registerBody.Email,
            Password = registerBody.Password
        };

        // Act
        HttpResponseMessage response = await _client.PostAsJsonAsync("/api/auth/login", loginBody);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Login_FoutWachtwoord_Geeft401()
    {
        // Arrange
        RegisterDto registerBody = NieuweGebruiker();
        await _client.PostAsJsonAsync("/api/auth/register", registerBody);
        LoginDto loginBody = new LoginDto
        {
            Email = registerBody.Email,
            Password = "Fout123!"
        };

        // Act
        HttpResponseMessage response = await _client.PostAsJsonAsync("/api/auth/login", loginBody);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Register_NieuweGebruiker_KrijgtRolGast()
    {
        // Arrange
        RegisterDto registerBody = NieuweGebruiker();
        await _client.PostAsJsonAsync("/api/auth/register", registerBody);
        LoginDto loginBody = new LoginDto
        {
            Email = registerBody.Email,
            Password = registerBody.Password
        };
        await _client.PostAsJsonAsync("/api/auth/login", loginBody);

        ProjectInputDto projectBody = new ProjectInputDto
        {
            Titel = "Gastproject",
            Beschrijving = "Test",
            Categorie = "Web",
            GitHubUrl = "https://github.com/test/gastproject",
            Datum = DateTime.UtcNow
        };

        // Act
        HttpResponseMessage response = await _client.PostAsJsonAsync("/api/projects", projectBody);

        // Assert
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Me_NaInloggen_GeeftEmailEnRolGast()
    {
        // Arrange
        RegisterDto body = NieuweGebruiker();
        await _client.PostAsJsonAsync("/api/auth/register", body);
        await _client.PostAsJsonAsync("/api/auth/login", new LoginDto { Email = body.Email, Password = body.Password });

        // Act
        HttpResponseMessage response = await _client.GetAsync("/api/auth/me");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        string json = await response.Content.ReadAsStringAsync();
        Assert.Contains(body.Email, json);
        Assert.Contains("Gast", json);
    }

    [Fact]
    public async Task Me_NietIngelogd_Geeft401()
    {
        HttpResponseMessage response = await _factory.CreateApiClient().GetAsync("/api/auth/me");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Logout_DaarnaIsMeWeer401()
    {
        // Arrange
        RegisterDto body = NieuweGebruiker();
        await _client.PostAsJsonAsync("/api/auth/register", body);
        await _client.PostAsJsonAsync("/api/auth/login", new LoginDto { Email = body.Email, Password = body.Password });

        // Act
        HttpResponseMessage logout = await _client.PostAsync("/api/auth/logout", null);
        HttpResponseMessage me = await _client.GetAsync("/api/auth/me");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, logout.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, me.StatusCode);
    }

    [Fact]
    public async Task Schrijfactie_ZonderCsrfToken_Geeft400()
    {
        // Arrange: een client zónder CsrfHandler, dus zonder X-CSRF-TOKEN-header
        HttpClient zonderCsrf = _factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost")
        });

        // Act
        HttpResponseMessage response = await zonderCsrf.PostAsJsonAsync("/api/auth/register", NieuweGebruiker());

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    private static RegisterDto NieuweGebruiker(string password = "Test123!Aa")
    {
        return new RegisterDto
        {
            Email = $"test-{Guid.NewGuid():N}@test.nl",
            Password = password
        };
    }
}
