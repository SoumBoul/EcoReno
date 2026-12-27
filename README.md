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

### 1. Prérequis

- .NET SDK 10
- Git
- PowerShell

### 2. Récupération du projet

```powershell
git clone https://github.com/SoumBoul/EcoReno.git
cd EcoReno
```

### 3. Configuration des User Secrets

Pour une première installation, générer une clé JWT aléatoire :

```powershell
$octets = New-Object byte[] 32
$generateur = [System.Security.Cryptography.RandomNumberGenerator]::Create()
$generateur.GetBytes($octets)
$cle = [Convert]::ToBase64String($octets)
$generateur.Dispose()

dotnet user-secrets set "Jwt:Key" $cle --project EcoReno.csproj
```

Définir les mots de passe locaux de démonstration en remplaçant
les valeurs entre guillemets par des mots de passe de son choix :

```powershell
dotnet user-secrets set "TestUsers:AdminPassword" "MotDePasseAdmin" --project EcoReno.csproj
dotnet user-secrets set "TestUsers:EmployePassword" "MotDePasseEmploye1" --project EcoReno.csproj
dotnet user-secrets set "TestUsers:EmployePassword2" "MotDePasseEmploye2" --project EcoReno.csproj
```

Les secrets ne doivent jamais être publiés sur GitHub.

### 4. Initialisation du projet

```powershell
powershell -NoProfile -ExecutionPolicy RemoteSigned -File .\initialiser.ps1
```

Le script restaure les outils et les dépendances, applique
les migrations et initialise les données de démonstration.

### 5. Lancement de l'application

```powershell
dotnet dev-certs https --trust
dotnet run --launch-profile https
```

- Application : https://localhost:7110/Compte/Login
- Swagger : https://localhost:7110/swagger

### 6. Comptes de démonstration

| Compte | Identifiant |
|---|---|
| Administrateur | admin@gmail.com |
| Employé 1 | employe@gmail.com |
| Employé 2 | employe2@gmail.com |

Utiliser les mots de passe définis à l'étape 3.

L'initialisation ne réinitialise pas les mots de passe des
utilisateurs déjà présents dans une base existante.

## Documentation technique

- [Documentation API](Documentation/API.md)
- [Documentation front-end](Documentation/Frontend.md)
- [Audits Lighthouse](Documentation/Audits/README.md)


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
