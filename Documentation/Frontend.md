
# Documentation technique du front-end – EcoReno

## Technologies

- ASP.NET Core MVC
- Razor (.cshtml)
- HTML5
- CSS3

## Architecture

Les vues Razor sont situées dans le dossier Views.
Les contrôleurs MVC sont situés dans Controllers/Web.
La feuille de styles commune est wwwroot/Style.css.

Les contrôleurs MVC utilisent directement les services métier,
également utilisés par les contrôleurs API REST.
Cette organisation évite de dupliquer les règles métier.

## Interfaces utilisateur

| Page | Fonctionnalité |
|---|---|
| Login | Authentification |
| AfficherListeDemandes | Consultation et filtrage des demandes |
| CreerDemande | Création d'une demande |
| AfficherDetailsDemande | Consultation des détails |
| ModifierDemande | Modification et changement de statut |
| AfficherListeClients | Consultation des clients |
| CreerClient | Création d'un client |
| ConsulterClient | Consultation d'un client |
| UpdateClient | Modification d'un client |

## Responsive design

L'interface s'adapte aux différentes tailles d'écran grâce à :

- CSS Grid et dimensions flexibles.
- Largeur maximale du conteneur de 1300 pixels.
- Media queries aux seuils de 760 et 480 pixels.
- Défilement horizontal des tableaux sur les petits écrans.

## Accessibilité

- Balises HTML sémantiques.
- Labels associés aux champs de formulaire.
- Contraste des champs amélioré.
- Indicateur de focus visible au clavier.
- Zones cliquables du tableau de 48 pixels minimum.
- En-têtes de colonnes identifiés par scope="col".

## Sécurité

- JWT conservé dans un cookie HttpOnly, Secure et SameSite Strict.
- Protection des formulaires POST par jeton anti-CSRF.
- Validation des données côté serveur.
- Affichage des actions selon les droits de l'utilisateur.
- Vérification des autorisations dans les contrôleurs et services.

## Audits et vérifications

Les rapports Lighthouse, les résultats des tests manuels
et la capture mobile sont disponibles dans le dossier :

[Audits d'accessibilité et de performance](Audits/README.md)
