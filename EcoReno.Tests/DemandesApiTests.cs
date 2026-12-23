
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using EcoReno.Models;
using Xunit;

namespace EcoReno.Tests;

public class DemandesApiTests
    : IClassFixture<EcoRenoWebApplicationFactory>
{
    private readonly HttpClient _client;

    public DemandesApiTests(
        EcoRenoWebApplicationFactory factory)
    {
        _client = factory.CreateClient(
            new Microsoft.AspNetCore.Mvc.Testing
                .WebApplicationFactoryClientOptions
            {
                BaseAddress = new Uri("https://localhost")
            });
    }

    // Méthode commune : authentification JWT
    private async Task AuthenticateAsync(bool isAdmin = false)
    {
        var response = await _client.PostAsJsonAsync(
            "/api/auth/login",
            new
            {
                email = isAdmin
                    ? "admin@example.com"
                    : "employe@example.com",

                motDePasse = isAdmin
                    ? "AdminTest123!"
                    : "EmployeTest123!"
            });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var result = await response.Content
            .ReadFromJsonAsync<JsonElement>();

        var token = result.GetProperty("token").GetString();

        Assert.False(string.IsNullOrWhiteSpace(token));

        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);
    }

    // Méthode commune : création d'une demande
    private async Task<long> CreateDemandeAsync()
    {
        var response = await _client.PostAsJsonAsync(
            "/api/demandes",
            new
            {
                clientId = 1,
                description = "Isolation thermique",
                typeRenovation = 0
            });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var result = await response.Content
            .ReadFromJsonAsync<JsonElement>();

        return result.GetProperty("id").GetInt64();
    }

    // US1 : Authentification réussie
    [Fact]
    public async Task ShouldLoginSuccessfully()
    {
        await AuthenticateAsync();
    }

    // US1 : Mot de passe incorrect
    [Fact]
    public async Task ShouldRejectInvalidCredentials()
    {
        var response = await _client.PostAsJsonAsync(
            "/api/auth/login",
            new
            {
                email = "employe@example.com",
                motDePasse = "Incorrect"
            });

        Assert.Equal(
            HttpStatusCode.Unauthorized,
            response.StatusCode);
    }

    // US1 : Accès sans JWT
    [Fact]
    public async Task ShouldRejectUnauthenticatedUser()
    {
        var response = await _client.GetAsync("/api/demandes");

        Assert.Equal(
            HttpStatusCode.Unauthorized,
            response.StatusCode);
    }

    // US2 : Création d'une demande
    [Fact]
    public async Task ShouldCreateDemande()
    {
        await AuthenticateAsync();

        var id = await CreateDemandeAsync();

        Assert.True(id > 0);
    }

    // La création n'accepte pas les valeurs réservées au serveur.
    [Fact]
    public async Task ShouldIgnoreServerManagedFieldsOnCreation()
    {
        await AuthenticateAsync();

        var response = await _client.PostAsJsonAsync("/api/demandes", new
        {
            clientId = 1,
            description = "Isolation thermique",
            typeRenovation = 0,
            id = 999999,
            reference = "FAUSSE-REFERENCE",
            employeId = 1,
            status = (int)DemandeStatus.Terminee
        });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var demande = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.NotEqual(999999L, demande.GetProperty("id").GetInt64());
        Assert.NotEqual("FAUSSE-REFERENCE", demande.GetProperty("reference").GetString());
        Assert.Equal(2L, demande.GetProperty("employeId").GetInt64());
        Assert.Equal((int)DemandeStatus.Recue, demande.GetProperty("status").GetInt32());
    }

    // US3 : Consultation des demandes
    [Fact]
    public async Task ShouldListDemandes()
    {
        await AuthenticateAsync();

        await CreateDemandeAsync();

        var response = await _client.GetAsync("/api/demandes");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var demandes = await response.Content
            .ReadFromJsonAsync<List<JsonElement>>();

        Assert.NotNull(demandes);
        Assert.NotEmpty(demandes);
    }

    // US4 : Consultation des détails
    [Fact]
    public async Task ShouldGetDemandeDetails()
    {
        await AuthenticateAsync();

        var id = await CreateDemandeAsync();

        var response = await _client.GetAsync(
            $"/api/demandes/{id}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var demande = await response.Content
            .ReadFromJsonAsync<JsonElement>();

        Assert.Equal(id, demande.GetProperty("id").GetInt64());
    }

    // US4 : Demande inexistante
    [Fact]
    public async Task ShouldReturnNotFound()
    {
        await AuthenticateAsync();

        var response = await _client.GetAsync(
            "/api/demandes/999999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    // RG1 : Client inexistant
    [Fact]
    public async Task ShouldRejectUnknownClient()
    {
        await AuthenticateAsync();

        var response = await _client.PostAsJsonAsync(
            "/api/demandes",
            new
            {
                clientId = 999999,
                description = "Travaux de rénovation",
                typeRenovation = 0
            });

        Assert.Equal(
            HttpStatusCode.BadRequest,
            response.StatusCode);
    }

    // US5 et RG4 : Modifier sa propre demande
    [Fact]
    public async Task ShouldUpdateOwnDemande()
    {
        await AuthenticateAsync();

        var id = await CreateDemandeAsync();

        var response = await _client.PutAsJsonAsync(
            $"/api/demandes/{id}",
            new
            {
                description = "Description modifiée"
            });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    // RG4 : Interdire la modification d'une autre demande
    [Fact]
    public async Task ShouldRejectUpdateOfAnotherDemande()
    {
        await AuthenticateAsync(isAdmin: true);

        var id = await CreateDemandeAsync();

        await AuthenticateAsync();

        var response = await _client.PutAsJsonAsync(
            $"/api/demandes/{id}",
            new
            {
                description = "Modification non autorisée"
            });

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    // RG2 : Montant obligatoire lors de la qualification
    [Fact]
    public async Task ShouldRequireEstimatedAmount()
    {
        await AuthenticateAsync();

        var id = await CreateDemandeAsync();

        var response = await _client.PutAsJsonAsync(
            $"/api/demandes/{id}",
            new
            {
                status = (int)DemandeStatus.EnQualification
            });

        Assert.Equal(
            HttpStatusCode.BadRequest,
            response.StatusCode);
    }

    // RG3 : Transition de statut interdite
    [Fact]
    public async Task ShouldRejectInvalidStatusTransition()
    {
        await AuthenticateAsync();

        var id = await CreateDemandeAsync();

        var response = await _client.PutAsJsonAsync(
            $"/api/demandes/{id}",
            new
            {
                status = (int)DemandeStatus.Terminee,
                montantEstime = 5000
            });

        Assert.Equal(
            HttpStatusCode.BadRequest,
            response.StatusCode);
    }

    // US6 : Réaffectation par un administrateur
    [Fact]
    public async Task ShouldAllowAdminReassignment()
    {
        await AuthenticateAsync(isAdmin: true);

        var id = await CreateDemandeAsync();

        var response = await _client.PutAsJsonAsync(
            $"/api/demandes/{id}",
            new
            {
                employeId = 2
            });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var demande = await response.Content
            .ReadFromJsonAsync<JsonElement>();

        Assert.Equal(
            2L,
            demande.GetProperty("employeId").GetInt64());
    }

    // US6 et RG4 : Réaffectation interdite à un employé
    [Fact]
    public async Task ShouldRejectEmployeeReassignment()
    {
        await AuthenticateAsync();

        var id = await CreateDemandeAsync();

        var response = await _client.PutAsJsonAsync(
            $"/api/demandes/{id}",
            new
            {
                employeId = 1
            });

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }
    // Le DTO commun doit conserver la validation spécifique à la création.
    [Theory]
    [InlineData(null, "Description", 0)]
    [InlineData(1, null, 0)]
    [InlineData(1, "Description", null)]
    public async Task ShouldRejectMissingRequiredCreateFields(
        int? clientId, string? description, int? typeRenovation)
    {
        await AuthenticateAsync();
        var response = await _client.PostAsJsonAsync("/api/demandes", new
        {
            clientId,
            description,
            typeRenovation
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task ShouldKeepServerManagedFieldsOnUpdate()
    {
        await AuthenticateAsync();
        var id = await CreateDemandeAsync();
        var before = await _client.GetFromJsonAsync<JsonElement>($"/api/demandes/{id}");

        var response = await _client.PutAsJsonAsync($"/api/demandes/{id}", new
        {
            id = 999999,
            clientId = 999999,
            reference = "FAUSSE-REFERENCE",
            dateCreation = "2000-01-01T00:00:00Z",
            description = "Nouvelle description"
        });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var after = await response.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(id, after.GetProperty("id").GetInt64());
        Assert.Equal(before.GetProperty("clientId").GetInt64(), after.GetProperty("clientId").GetInt64());
        Assert.Equal(before.GetProperty("reference").GetString(), after.GetProperty("reference").GetString());
        Assert.Equal(before.GetProperty("dateCreation").GetString(), after.GetProperty("dateCreation").GetString());
        Assert.Equal(before.GetProperty("status").GetInt32(), after.GetProperty("status").GetInt32());
        Assert.Equal(before.GetProperty("typeRenovation").GetInt32(), after.GetProperty("typeRenovation").GetInt32());
        Assert.Equal("Nouvelle description", after.GetProperty("description").GetString());
    }

    // RG1 et US6 : la réassignation doit cibler un employé.
    [Fact]
    public async Task ShouldRejectReassignmentToAdmin()
    {
        await AuthenticateAsync(isAdmin: true);
        var id = await CreateDemandeAsync();

        // Affecter à l'employé puis tenter de réassigner à l'administrateur.
        var first = await _client.PutAsJsonAsync($"/api/demandes/{id}", new { employeId = 2 });
        Assert.Equal(HttpStatusCode.OK, first.StatusCode);

        var response = await _client.PutAsJsonAsync($"/api/demandes/{id}", new { employeId = 1 });
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
