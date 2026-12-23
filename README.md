# EcoReno

Application interne de gestion des demandes de rénovation. Elle associe une interface web MVC (Razor) à une API REST ASP.NET Core sécurisée par JWT.

## Organisation du code

| Dossier | Responsabilité |
| --- | --- |
| `Controllers/Api/` | Endpoints REST : échanges JSON et codes HTTP |
| `Controllers/Web/` | Pages et formulaires MVC |
| `Dtos/` | Données échangées entre les différentes couches |
| `Interfaces/` | Contrats des services |
| `Services/` | Règles métier, accès aux données et authentification |
| `Models/` | Entités métier et énumérations |
| `Data/` et `Migrations/` | Configuration et évolution de la base SQLite |
| `Views/` et `wwwroot/` | Pages Razor et CSS |
| `EcoReno.Tests/` | Tests d'intégration |

Les contrôleurs API et web ont des noms simples (par exemple `DemandesController`) mais appartiennent à deux espaces de noms distincts. Ils utilisent les mêmes services : les règles métier ne sont pas dupliquées.

## Choix des DTO

- `ClientDto` : créer, consulter et modifier un client. L'identifiant est nul avant la création et attribué par le serveur. Seuls les champs autorisés sont copiés vers l'entité.
- `DemandeDto` : un seul contrat pour créer, consulter et modifier une demande. Les propriétés optionnelles sont nulles lorsqu'aucune modification n'est demandée. Le service vérifie que le client, le type et la description sont présents à la création. Il fixe lui-même la référence, le responsable, le statut initial et les dates. À la modification, l'identifiant, la référence, les dates de création et le client ne peuvent pas être modifiés par l'utilisateur.
- `UtilisateurDto` : informations nécessaires à la réaffectation, sans mot de passe.
- `LoginDto` et `LoginResponseDto` : identifiants de connexion en entrée et JWT en sortie. Ils restent séparés pour ne jamais renvoyer le mot de passe.

Le choix d'un DTO unique par entité rend cet exercice plus simple à lire. Dans un projet plus important, des contrats distincts de création, de modification et de réponse peuvent être préférables : Swagger expose ici toutes les propriétés du DTO commun, mais le service applique uniquement les champs autorisés par opération.

## Installation et lancement

Prérequis : .NET SDK 10 et les outils EF Core.

Le fichier `EcoReno.slnx` contient uniquement l'application et son projet de tests. Ouvrir cette solution dans Visual Studio.

Les secrets de développement sont gérés hors du code avec .NET User Secrets : `Jwt:Key`, `TestUsers:AdminPassword` et `TestUsers:EmployePassword`. Configurer ces valeurs localement avant de démarrer ou d'initialiser une nouvelle base. Ne jamais les publier sur GitHub.

Depuis le dossier contenant `EcoReno.csproj` :

```powershell
dotnet restore
dotnet ef database update
dotnet run --launch-profile https
```

Ouvrir https://localhost:7110/Compte/Login. Swagger est disponible en développement sur https://localhost:7110/swagger.

Pour une installation déjà existante, conserver ses User Secrets ainsi que sa base SQLite dans une sauvegarde locale. La refactorisation ne modifie pas les entités ni les migrations.

## Tests

```powershell
dotnet test EcoReno.Tests/EcoReno.Tests.csproj
```

Les tests d'intégration utilisent une base SQLite en mémoire et des identifiants fictifs. Ils vérifient notamment l'authentification, les droits d'accès, le workflow, la validation des clients et les routes web.

## API REST

Les routes API et les noms des propriétés JSON restent inchangés. Les champs optionnels des modifications et les validations de création sont conservés.

| Méthode | Route | Accès |
| --- | --- | --- |
| POST | /api/auth/login | Public |
| GET | /api/clients | Authentifié |
| POST | /api/clients | Authentifié |
| GET | /api/clients/{id} | Authentifié |
| PUT | /api/clients/{id} | Authentifié |
| GET | /api/demandes | Authentifié |
| POST | /api/demandes | Authentifié |
| GET | /api/demandes/{id} | Authentifié |
| PUT | /api/demandes/{id} | Responsable ou admin |

Les pages web utilisent des noms explicites, par exemple :
- `/Compte/Login` : connexion.
- `/Clients/AfficherListeClients` : liste des clients.
- `/Clients/CreerClient` : création d’un client.
- `/Clients/ConsulterClient/{id}` : consultation d'un client.
- `/Clients/UpdateClient/{id}` : modification d'un client.
- `/Demandes/AfficherListeDemandes` : liste et filtres des demandes.
- `/Demandes/CreerDemande` : nouvelle demande.
- `/Demandes/AfficherDetailsDemande/{id}` : détail.
- `/Demandes/ModifierDemande/{id}` : modification.

## Notes

La base de données locale, les secrets, les fichiers de compilation et les réglages personnels de Visual Studio ne doivent pas être ajoutés au dépôt.

## Reprendre une installation existante après cette refactorisation

- Ne supprimez pas le dossier original. Ce ZIP contient uniquement le code source, pas la base SQLite.
- Fermez Visual Studio, l'application et DB Browser avant de sauvegarder les données.
- Pour conserver les données existantes, utilisez une copie de sauvegarde cohérente de la base (si un fichier `-wal` est présent, ne copiez pas le fichier `.db` seul). Placez la sauvegarde dans le nouveau dossier, sous le nom `ecoreno.db`.
- Les entités, les migrations et l'identifiant User Secrets ont été conservés. Une base déjà à jour ne nécessite aucune nouvelle migration.
- Avant la soutenance, exécutez `dotnet build EcoReno.slnx` puis `dotnet test EcoReno.slnx`. Testez aussi la création, la consultation et la modification des clients dans le navigateur.
