using System.Net;
using System.Net.Http.Json;
using WebApplication1.Tests;

namespace WebApplication1.Tests
{
    public class ProjectsTests : IClassFixture<TestApiFactory>
    {
        private readonly TestApiFactory _factory;

        public ProjectsTests(TestApiFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task GetAll_ZonderInloggen_Geeft200()
        {
            // Arrange
            HttpClient client = _factory.CreateApiClient();
            // Act
            HttpResponseMessage response = await client.GetAsync("/api/projects");
            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task GetById_BestaandId_Geeft200()
        {
            // Arrange
            HttpClient client = await _factory.CreateClientAsRoleAsync("Editor");
            int id = await CreateProjectAsync(client);
            // Act
            HttpResponseMessage response = await client.GetAsync($"/api/projects/{id}");
            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task GetById_OnbekendId_Geeft404()
        {
            // Arrange
            HttpClient client = _factory.CreateApiClient();
            // Act
            HttpResponseMessage response = await client.GetAsync("/api/projects/999999");
            // Assert
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task Post_ZonderInloggen_Geeft401()
        {
            // Arrange
            HttpClient client = _factory.CreateApiClient();
            // Act
            HttpResponseMessage response = await client.PostAsJsonAsync("/api/projects", TestData.Project);
            // Assert
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task Put_ZonderInloggen_Geeft401()
        {
            // Arrange
            HttpClient client = _factory.CreateApiClient();
            // Act
            HttpResponseMessage response = await client.PutAsJsonAsync("/api/projects/1", TestData.Project);
            // Assert
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task Delete_ZonderInloggen_Geeft401()
        {
            // Arrange
            HttpClient client = _factory.CreateApiClient();
            // Act
            HttpResponseMessage response = await client.DeleteAsync("/api/projects/1");
            // Assert
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task Post_AlsGast_Geeft403()
        {
            // Arrange
            HttpClient client = await _factory.CreateClientAsRoleAsync("Gast");
            // Act
            HttpResponseMessage response = await client.PostAsJsonAsync("/api/projects", TestData.Project);
            // Assert
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }

        [Fact]
        public async Task Put_AlsGast_Geeft403()
        {
            // Arrange
            HttpClient client = await _factory.CreateClientAsRoleAsync("Gast");
            // Act
            HttpResponseMessage response = await client.PutAsJsonAsync("/api/projects/1", TestData.Project);
            // Assert
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }

        [Fact]
        public async Task Delete_AlsGast_Geeft403()
        {
            // Arrange
            HttpClient client = await _factory.CreateClientAsRoleAsync("Gast");
            // Act
            HttpResponseMessage response = await client.DeleteAsync("/api/projects/1");
            // Assert
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }

        [Fact]
        public async Task Post_AlsEditor_Geeft201_EnProjectBestaat()
        {
            // Arrange
            HttpClient client = await _factory.CreateClientAsRoleAsync("Editor");
            // Act
            HttpResponseMessage response = await client.PostAsJsonAsync("/api/projects", TestData.Project);
            // Assert
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
            int id = await TestData.GetIdAsync(response);
            Assert.Equal(HttpStatusCode.OK, (await client.GetAsync($"/api/projects/{id}")).StatusCode);
        }

        [Fact]
        public async Task Put_AlsEditor_Geeft204_EnProjectIsAangepast()
        {
            // Arrange
            HttpClient client = await _factory.CreateClientAsRoleAsync("Editor");
            int id = await CreateProjectAsync(client);
            var changed = new { Titel = "Aangepast", Beschrijving = "Nieuw", Categorie = "Web", GitHubUrl = "https://github.com/test/changed", Datum = DateTime.UtcNow };
            // Act
            HttpResponseMessage response = await client.PutAsJsonAsync($"/api/projects/{id}", changed);
            // Assert
            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
            string body = await (await client.GetAsync($"/api/projects/{id}")).Content.ReadAsStringAsync();
            Assert.Contains("Aangepast", body);
        }

        [Fact]
        public async Task Delete_AlsEditor_Geeft204_EnProjectIsWeg()
        {
            // Arrange
            HttpClient client = await _factory.CreateClientAsRoleAsync("Editor");
            int id = await CreateProjectAsync(client);
            // Act
            HttpResponseMessage response = await client.DeleteAsync($"/api/projects/{id}");
            // Assert
            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
            Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync($"/api/projects/{id}")).StatusCode);
        }

        [Fact]
        public async Task Post_AlsAdmin_Geeft201()
        {
            // Arrange
            HttpClient client = await _factory.CreateClientAsRoleAsync("Admin");
            // Act
            HttpResponseMessage response = await client.PostAsJsonAsync("/api/projects", TestData.Project);
            // Assert
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        }

        [Fact]
        public async Task Put_AlsAdmin_Geeft204()
        {
            // Arrange
            HttpClient client = await _factory.CreateClientAsRoleAsync("Admin");
            int id = await CreateProjectAsync(client);
            // Act
            HttpResponseMessage response = await client.PutAsJsonAsync($"/api/projects/{id}", TestData.Project);
            // Assert
            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        }

        [Fact]
        public async Task Delete_AlsAdmin_Geeft204()
        {
            // Arrange
            HttpClient client = await _factory.CreateClientAsRoleAsync("Admin");
            int id = await CreateProjectAsync(client);
            // Act
            HttpResponseMessage response = await client.DeleteAsync($"/api/projects/{id}");
            // Assert
            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        }

        [Fact]
        public async Task Put_OnbekendId_Geeft404()
        {
            // Arrange
            HttpClient client = await _factory.CreateClientAsRoleAsync("Editor");
            // Act
            HttpResponseMessage response = await client.PutAsJsonAsync("/api/projects/999999", TestData.Project);
            // Assert
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task Delete_OnbekendId_Geeft404()
        {
            // Arrange
            HttpClient client = await _factory.CreateClientAsRoleAsync("Editor");
            // Act
            HttpResponseMessage response = await client.DeleteAsync("/api/projects/999999");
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
            HttpResponseMessage response = await client.PostAsync("/api/projects", invalidJson);
            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        private static async Task<int> CreateProjectAsync(HttpClient client)
        {
            HttpResponseMessage response = await client.PostAsJsonAsync("/api/projects", TestData.Project);
            response.EnsureSuccessStatusCode();
            return await TestData.GetIdAsync(response);
        }
    }
}