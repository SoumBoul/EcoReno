# EcoReno

Application interne de gestion des demandes de rénovation énergétique,
développée avec ASP.NET Core MVC et une API REST sécurisée par JWT.

## Fonctionnalités

- Authentification et gestion des rôles.
- Création, consultation et modification des clients.
- Création, consultation et filtrage des demandes.
- Gestion des statuts des demandes.
- Modification des demandes selon les droits de l'utilisateur.
- Réassignation des demandes par l'administrateur.

## Technologies

- C# et .NET 10
- ASP.NET Core MVC et API REST
- Entity Framework Core
- SQLite
- JWT et BCrypt
- Swagger
- HTML, CSS et Razor
- xUnit

## Organisation du code

| Dossier | Responsabilité |
| --- | --- |
| `Controllers/Api/` | Contrôleurs API REST |
| `Controllers/Web/` | Contrôleurs MVC |
| `Dtos/` | Transfert et validation des données |
| `Services/` | Logique métier |
| `Services/Interfaces/` | Contrats des services |
| `Data/` | Configuration de la base de données |
| `Data/Models/` | Entités métier et énumérations |
| `Migrations/` | Migrations Entity Framework Core |
| `Views/` | Interfaces utilisateur Razor |
| `wwwroot/` | Ressources statiques |
| `EcoReno.Tests/` | Tests d'intégration |

Les contrôleurs Web et API utilisent les mêmes services
afin de centraliser les règles métier.

## DTO

- `ClientDto` : gestion des informations des clients.
- `DemandeDto` : gestion des demandes de rénovation.
- `UtilisateurDto` : informations des utilisateurs.
- `LoginDto` : informations de connexion.
- `TokenDTO` : token JWT retourné après authentification.

## Installation et lancement

Prérequis : .NET SDK 10 et les outils Entity Framework Core.

Configurer les User Secrets suivants :

- `Jwt:Key` : clé JWT aléatoire.
- `TestUsers:AdminPassword` : mot de passe administrateur.
- `TestUsers:EmployePassword` : mot de passe du premier employé.
- `TestUsers:EmployePassword2` : mot de passe du deuxième employé.

Depuis le dossier contenant `EcoReno.csproj` :

```powershell
dotnet restore
dotnet ef database update -- --environment Development
dotnet run --launch-profile https
```

Application : https://localhost:7110/Compte/Login

Swagger : https://localhost:7110/swagger

## Tests

```powershell
dotnet test EcoReno.slnx
```

Les tests d'intégration vérifient l'authentification,
les autorisations, les clients et les demandes.

Résultat de validation : 34 tests réussis.

## Sécurité

- Authentification par JWT.
- Hachage des mots de passe avec BCrypt.
- Contrôle des autorisations côté serveur.
- Protection des formulaires contre les attaques CSRF.
- Gestion des secrets en dehors du dépôt GitHub.
- Validation des données côté serveur.

La base SQLite locale et les secrets ne sont pas
versionnés sur GitHub.
