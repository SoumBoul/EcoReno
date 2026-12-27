
# Documentation technique de l'API EcoReno

## Informations générales

- Architecture : API REST ASP.NET Core.
- Format des échanges : JSON.
- Authentification : JWT Bearer.
- URL : https://localhost:7110
- Swagger : https://localhost:7110/swagger

## Endpoints

| Méthode | Route | Fonction |
|---|---|---|
| POST | /api/auth/login | Authentifier un utilisateur |
| GET | /api/clients | Lister les clients |
| GET | /api/clients/{id} | Consulter un client |
| POST | /api/clients | Créer un client |
| PUT | /api/clients/{id} | Modifier un client |
| GET | /api/demandes | Lister et filtrer les demandes |
| GET | /api/demandes/{id} | Consulter une demande |
| POST | /api/demandes | Créer une demande |
| PUT | /api/demandes/{id} | Modifier ou réassigner une demande |

## Authentification et autorisations

L'endpoint de connexion est accessible sans authentification.

Les autres endpoints nécessitent un token JWT transmis dans
l'en-tête HTTP Authorization avec le préfixe Bearer.

Un employé peut uniquement modifier les demandes qui lui
sont affectées.

Un administrateur peut modifier toutes les demandes et les
réassigner à un employé.

## Filtrage des demandes

Exemple :

GET /api/demandes?statut=Recue&type=ISOLATION

Les filtres sont facultatifs et peuvent être combinés.

## Codes de réponse HTTP

| Code | Signification |
|---|---|
| 200 | Requête réussie |
| 201 | Ressource créée |
| 400 | Données invalides ou règle métier non respectée |
| 401 | Authentification absente ou invalide |
| 403 | Action non autorisée |
| 404 | Ressource introuvable |
| 500 | Erreur interne du serveur |

## Règles métier

- RG1 : Association d'un client et d'un employé existants.
- RG2 : Montant estimé obligatoire lors de la qualification.
- RG3 : Respect des transitions de statut autorisées.
- RG4 : Contrôle des droits selon le rôle de l'utilisateur.

## Cycle de vie d'une demande

Recue → EnQualification → DevisEnvoye → Planifiee → Terminee

Une demande peut également être refusée depuis les statuts
EnQualification ou DevisEnvoye.

## Validation et architecture

Les DTO permettent le transfert et la validation des données.

Les contrôleurs délèguent la logique métier aux services.
Les services utilisent Entity Framework Core pour accéder
à la base de données SQLite.

Les erreurs sont traitées avec des codes HTTP appropriés.
