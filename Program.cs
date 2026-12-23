
using EcoReno.Data;
using EcoReno.Interfaces;
using EcoReno.Models;
using EcoReno.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Configuration des Controllers MVC et API
builder.Services.AddControllersWithViews().ConfigureApiBehaviorOptions(options =>
    {
        options.InvalidModelStateResponseFactory = context =>
        {
            var errors = context.ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage);

            return new BadRequestObjectResult(new
            {
                code = "VALIDATION_ERROR",
                message = string.Join(" | ", errors)
            });
        };
    });
// Configuration OpenAPI et JWT dans Swagger
builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer(
        (document, context, cancellationToken) =>
        {
            document.Components ??= new OpenApiComponents();

            document.Components.SecuritySchemes ??=
                new Dictionary<string, IOpenApiSecurityScheme>();

            document.Components.SecuritySchemes["Bearer"] =
                new OpenApiSecurityScheme
                {
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    Description = "Saisir le token JWT"
                };

            return Task.CompletedTask;
        });

    options.AddOperationTransformer(
        (operation, context, cancellationToken) =>
        {
            var metadata = context.Description
                .ActionDescriptor.EndpointMetadata;

            if (metadata.OfType<IAuthorizeData>().Any()
                && !metadata.OfType<IAllowAnonymous>().Any())
            {
                operation.Security =
                    new List<OpenApiSecurityRequirement>
                    {
                        new OpenApiSecurityRequirement
                        {
                            [new OpenApiSecuritySchemeReference(
                                "Bearer", context.Document)]
                                = new List<string>()
                        }
                    };
            }

            return Task.CompletedTask;
        });
});


// Configuration de la base de données SQLite
builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlite(
        builder.Configuration.GetConnectionString("DefaultConnection"));

    // Initialisation des données de test
    if (builder.Environment.IsDevelopment())
    {
        options.UseSeeding((context, _) =>
        {
            InitializeData((AppDbContext)context);
        });

        options.UseAsyncSeeding(
            (context, _, cancellationToken) =>
            {
                InitializeData((AppDbContext)context);

                return Task.CompletedTask;
            });
    }
});


// Injection de dépendances
builder.Services.AddScoped<IClientService, ClientService>();
builder.Services.AddScoped<IDemandeService, DemandeService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IUtilisateurService, UtilisateurService>();


// US1 : Récupération de la clé secrète JWT
var secretKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException("Clé JWT manquante");


// US1 : Configuration de l'authentification JWT
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                // Utiliser le cookie uniquement pour les pages MVC
                if (!context.Request.Path.StartsWithSegments("/api")
                    && string.IsNullOrEmpty(
                        context.Request.Headers.Authorization))
                {
                    context.Token =context.Request.Cookies["AccessToken"];
                }

                return Task.CompletedTask;
            },

            OnChallenge = context =>
            {
                // Rediriger vers Login uniquement pour les pages MVC
                if (!context.Request.Path.StartsWithSegments("/api"))
                {
                    context.HandleResponse();

                    context.Response.Redirect("/Compte/Login");
                }

                return Task.CompletedTask;
            }
        };

        // Configuration de la validation du JWT
        options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,

                ValidIssuer = builder.Configuration["Jwt:Issuer"],
                ValidAudience = builder.Configuration["Jwt:Audience"],

                IssuerSigningKey = new SymmetricSecurityKey( Encoding.UTF8.GetBytes(secretKey)),

                ClockSkew = TimeSpan.Zero
            };
    });


// RG4 : Gestion des autorisations
builder.Services.AddAuthorization();


// Construction de l'application
var app = builder.Build();

// Gestion globale des erreurs API
app.UseWhen(context => context.Request.Path.StartsWithSegments("/api"), apiApp =>
    {
        // Gestion des exceptions inattendues
        apiApp.UseExceptionHandler(errorApp =>
        {
            errorApp.Run(async context =>
            {
                context.Response.StatusCode = 500;

                await context.Response.WriteAsJsonAsync(new
                {
                    code = "INTERNAL_SERVER_ERROR",
                    message = "Une erreur interne est survenue."
                });
            });
        });

        // Uniformisation des réponses HTTP sans contenu
        apiApp.UseStatusCodePages(async statusContext =>
        {
            var response = statusContext.HttpContext.Response;

            var error = response.StatusCode switch
            {
                400 => (
                    "VALIDATION_ERROR",
                    "Les données envoyées sont invalides."),

                401 => (
                    "UNAUTHORIZED",
                    "Authentification requise ou invalide."),

                403 => (
                    "FORBIDDEN",
                    "Vous ne disposez pas des droits nécessaires."),

                404 => (
                    "NOT_FOUND",
                    "Ressource introuvable."),

                500 => (
                    "INTERNAL_SERVER_ERROR",
                    "Une erreur interne est survenue."),

                _ => (
                    "HTTP_ERROR",
                    "Une erreur HTTP est survenue.")
            };

            await response.WriteAsJsonAsync(new
            {
                code = error.Item1,
                message = error.Item2
            });
        });
    });



// Configuration OpenAPI et Swagger en développement
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwaggerUI(options =>
    {
        options.RoutePrefix = "swagger";

        options.SwaggerEndpoint(
            "/openapi/v1.json",
            "EcoReno API v1");
    });
}


// Redirection HTTP vers HTTPS
app.UseHttpsRedirection();


// Accès aux fichiers statiques : CSS, JavaScript, images
app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Compte}/{action=Login}/{id?}");


app.Run();


// Initialisation des données de test
void InitializeData(AppDbContext context)
{
    // US1 : Création de l'administrateur
    // Création du premier employé

    if (!context.Utilisateurs.Any(u => u.Email == "admin@gmail.com"))
    {
        context.Utilisateurs.Add(new Utilisateur
        {
            Nom = "Administrateur",
            Email = "admin@gmail.com",
            MotDePasse = BCrypt.Net.BCrypt.HashPassword(
                builder.Configuration["TestUsers:AdminPassword"]
                ?? throw new InvalidOperationException(
                    "Mot de passe administrateur manquant")),

            Role = Role.ADMIN
        });
    }
    if (!context.Utilisateurs.Any(
        u => u.Email == "employe@gmail.com"))
    {
        context.Utilisateurs.Add(new Utilisateur
        {
            Nom = "Assim Feg",
            Email = "employe@gmail.com",
            MotDePasse = BCrypt.Net.BCrypt.HashPassword(
                builder.Configuration["TestUsers:EmployePassword"]
                ?? throw new InvalidOperationException(
                    "Mot de passe employé manquant")),

            Role = Role.EMPLOYE
        });
    }

    // Création du deuxième employé
    if (!context.Utilisateurs.Any(
        u => u.Email == "employe2@gmail.com"))
    {
        context.Utilisateurs.Add(new Utilisateur
        {
            Nom = "David Boul",
            Email = "employe2@gmail.com",
            MotDePasse = BCrypt.Net.BCrypt.HashPassword(
                builder.Configuration["TestUsers:EmployePassword2"]
                ?? throw new InvalidOperationException(
                    "Mot de passe employé 2 manquant")),

            Role = Role.EMPLOYE
        });
    
}

    // US2 et RG1 : Création des clients de test
    if (!context.Clients.Any())
    {
        context.Clients.AddRange(
            new Client
            {
                Nom = "David Boul",
                Email = "david@gmail.com",
                AdresseLogement = "10 rue des Lilas"
            },
            new Client
            {
                Nom = "Wissam Boul",
                Email = "wissam@gmail.com",
                AdresseLogement = "20 rue des Roses"
            },
            new Client
            {
                Nom = "Rayan Feg",
                Email = "rayan@gmail.com",
                AdresseLogement = "30 rue des Fleurs"
            }
        );
    }

    
    context.SaveChanges();
}

// Point d'entrée accessible aux tests d'intégration.
public partial class Program { }
