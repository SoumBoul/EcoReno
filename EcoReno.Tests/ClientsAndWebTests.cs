using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace EcoReno.Tests;

public class ClientsAndWebTests : IClassFixture<EcoRenoWebApplicationFactory>
{
    private readonly HttpClient _client;

    public ClientsAndWebTests(EcoRenoWebApplicationFactory factory)
    {
        _client = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost"),
            AllowAutoRedirect = false
        });
    }

    private async Task AuthenticateAsync()
    {
        var response = await _client.PostAsJsonAsync("/api/auth/login", new
        {
            email = "employe@example.com",
            motDePasse = "EmployeTest123!"
        });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var result = await response.Content.ReadFromJsonAsync<JsonElement>();
        var token = result.GetProperty("token").GetString();
        Assert.False(string.IsNullOrWhiteSpace(token));
        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);
    }

    [Fact]
    public async Task ShouldIgnoreClientSuppliedId()
    {
        await AuthenticateAsync();

        var response = await _client.PostAsJsonAsync("/api/clients", new
        {
            id = 999999,
            nom = "Nouveau client de test",
            email = "nouveau@example.com",
            adresseLogement = "Adresse de test"
        });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var created = await response.Content.ReadFromJsonAsync<JsonElement>();
        var id = created.GetProperty("id").GetInt64();
        Assert.True(id > 0);
        Assert.NotEqual(999999L, id);
        Assert.Equal("Nouveau client de test", created.GetProperty("nom").GetString());

        var listResponse = await _client.GetAsync("/api/clients");
        Assert.Equal(HttpStatusCode.OK, listResponse.StatusCode);
        var clients = await listResponse.Content.ReadFromJsonAsync<List<JsonElement>>();
        Assert.NotNull(clients);
        Assert.Contains(clients, client => client.GetProperty("id").GetInt64() == id);
    }

    [Fact]
    public async Task ShouldRejectInvalidClient()
    {
        await AuthenticateAsync();

        var response = await _client.PostAsJsonAsync("/api/clients", new
        {
            nom = "",
            email = "invalide",
            adresseLogement = ""
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task ShouldRedirectUnauthenticatedWebUser()
    {
        var response = await _client.GetAsync("/Demandes/AfficherListeDemandes");

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal("/Compte/Login", response.Headers.Location?.OriginalString);
    }

    [Theory]
    [InlineData("/Clients/AfficherListeClients")]
    [InlineData("/Clients/CreerClient")]
    [InlineData("/Demandes/AfficherListeDemandes")]
    [InlineData("/Demandes/CreerDemande")]
    public async Task ShouldRenderRenamedWebRoutes(string url)
    {
        await AuthenticateAsync();

        var response = await _client.GetAsync(url);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("text/html", response.Content.Headers.ContentType?.MediaType);
    }
    [Fact]
    public async Task ShouldConsultAndUpdateExistingClient()
    {
        await AuthenticateAsync();

        var createdResponse = await _client.PostAsJsonAsync("/api/clients", new
        {
            nom = "Client à modifier",
            email = "modifier@example.com",
            adresseLogement = "Adresse initiale"
        });
        Assert.Equal(HttpStatusCode.Created, createdResponse.StatusCode);
        var created = await createdResponse.Content.ReadFromJsonAsync<JsonElement>();
        var id = created.GetProperty("id").GetInt64();

        var response = await _client.GetAsync($"/api/clients/{id}");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var updatedResponse = await _client.PutAsJsonAsync($"/api/clients/{id}", new
        {
            id = 999999,
            nom = "Client modifié",
            email = "modifier@example.com",
            telephone = "0102030405",
            adresseLogement = "Nouvelle adresse"
        });

        Assert.Equal(HttpStatusCode.OK, updatedResponse.StatusCode);
        var updated = await updatedResponse.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(id, updated.GetProperty("id").GetInt64());
        Assert.Equal("Client modifié", updated.GetProperty("nom").GetString());

        var stored = await _client.GetFromJsonAsync<JsonElement>($"/api/clients/{id}");
        Assert.Equal("Nouvelle adresse", stored.GetProperty("adresseLogement").GetString());
    }

    [Fact]
    public async Task ShouldReturnNotFoundForUnknownClient()
    {
        await AuthenticateAsync();
        var response = await _client.GetAsync("/api/clients/999999");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task ShouldRejectInvalidClientUpdate()
    {
        await AuthenticateAsync();
        var response = await _client.PutAsJsonAsync("/api/clients/1", new
        {
            nom = "",
            email = "invalide",
            adresseLogement = ""
        });
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task ShouldRejectUnauthenticatedClientUpdate()
    {
        var response = await _client.PutAsJsonAsync("/api/clients/1", new
        {
            nom = "Client",
            email = "client@example.com",
            adresseLogement = "Adresse"
        });
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Theory]
    [InlineData("/Clients/ConsulterClient/1")]
    [InlineData("/Clients/UpdateClient/1")]
    public async Task ShouldRenderClientPages(string url)
    {
        await AuthenticateAsync();
        var response = await _client.GetAsync(url);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("text/html", response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task ShouldRejectWebUpdateWithoutAntiForgeryToken()
    {
        await AuthenticateAsync();

        var response = await _client.PostAsync("/Clients/UpdateClient/1",
            new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["Nom"] = "Client",
                ["Email"] = "client@example.com",
                ["AdresseLogement"] = "Adresse"
            }));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
