# CarRental - Gestion de location de voitures

Application web ASP.NET Core MVC (.NET 10) + SQL Server pour gérer une agence de location :
véhicules, clients, locations, paiements, dépenses et statistiques financières.

## Lancer le projet

1. Ouvrir `CarRental.slnx` avec Visual Studio 2022/2026 (ou `dotnet run` dans le dossier).
2. Vérifier la chaîne de connexion `CarRentalDb` dans `appsettings.json`.
3. Lancer (F5). Au démarrage, la table **Expenses** (dépenses) est créée automatiquement si elle n'existe pas.

> **Base de données de démonstration (optionnel)** : le script `Database/demo_data.sql` crée une base vide
> avec 6 voitures (qui correspondent aux 6 photos), des clients, des locations, des paiements et des dépenses,
> pour voir un tableau de bord rempli. À utiliser seulement sur une base **vide** (il s'arrête si les tables existent).

## Structure du projet

```
CarRental/
├── Controllers/      Une classe par page : Home (dashboard), Cars, Clients, Rentals,
│                     Payments, Expenses, Finance
├── Models/           Les tables : Car, Client, Rental, Payment, Expense
│   └── ViewModels.cs Classes qui transportent les chiffres vers les vues (dashboard, rapport...)
├── Data/             CarRentalContext : lien entre C# et SQL Server (Entity Framework)
├── Helpers/          FinanceHelper (calculs communs), UiHelper (textes, couleurs, format MAD)
├── Views/            Pages HTML (Razor) : un dossier par controller + Shared/_Layout
├── Database/         Scripts SQL (table Expenses + données de démonstration)
├── wwwroot/
│   ├── css/site.css  Tout le design (couleurs, cartes, graphiques, planning)
│   ├── js/site.js    Petit JavaScript (menu mobile, confirmation, aperçu photo)
│   ├── images/cars/  Photos : car_{id}.jpg  (ex : car_3.jpg pour la voiture n°3)
│   └── lib/          Bootstrap, Bootstrap Icons, police Inter, jQuery (en local, fonctionne sans internet)
└── Program.cs        Démarrage de l'application
```

## Aperçu

### Tableau de bord
![Tableau de bord](docs/Dashboard.png)

### Boutique
![Boutique](docs/Boutique.png)

### Véhicules
![Véhicules](docs/Cars.png)

### Clients
![Clients](docs/Clients.png)

### Locations
![Locations](docs/Rentals.png)

### Planning
![Planning](docs/Planning.png)

### Paiements
![Paiements](docs/Payments.png)

### Dépenses
![Dépenses](docs/Expenses.png)

### Rapport financier
![Rapport financier](docs/Finance.png)

## Fonctionnalités

**Existantes (améliorées)** : CRUD véhicules / clients, création de location (le véhicule passe en « Loué »),
retour du véhicule, annulation, paiements avec contrôle du reste à payer, recherche et filtres.

**Nouvelles**
- **Tableau de bord financier** : revenus encaissés, dépenses, bénéfice net et marge, reste à encaisser,
  évolution par rapport au mois dernier, graphique revenus / dépenses sur 6 mois, taux d'occupation de la flotte,
  panier moyen, durée moyenne, véhicules les plus rentables, répartition des paiements et des dépenses.
- **Alertes** : locations en retard et retours prévus dans les 3 jours.
- **Dépenses** : maintenance, carburant, assurance... (par véhicule ou générales) - servent à calculer le bénéfice.
- **Rapport financier** : choix de l'année, détail mois par mois, rentabilité de chaque véhicule, export CSV (Excel).
- **Boutique** : photos, filtres par statut, tri par prix, recherche, date de retour des voitures louées.
- **Photos** : photo téléchargeable dans le formulaire du véhicule (aperçu immédiat) ; image par défaut si aucune photo.
- **Planning** : calendrier de 30 jours montrant les locations de chaque véhicule.
- **Prolonger une location** (le prix est recalculé) et **reçu imprimable**.
- **Fiches** : historique et statistiques par véhicule et par client.
- Design moderne et adapté au téléphone.

## Comment ça marche (pour l'explication)

- **Modèle MVC** : le *Controller* récupère les données avec Entity Framework, prépare un modèle,
  et la *View* (Razor) affiche le HTML.
- **Statuts** : stockés en anglais dans la base (`Available`, `Rented`, `Active`...) et traduits à l'affichage
  par `UiHelper.StatusLabel`.
- **Bénéfice net** = paiements encaissés - dépenses (voir `HomeController.Index` et `FinanceHelper`).
- **Reste à payer** d'une location = `TotalPrice` - somme de ses paiements (propriété `RemainingAmount` du modèle `Rental`).
- **Location en retard** = statut `Active` et date de fin dépassée (`Rental.IsLate`).
- **Graphiques** : faits en HTML/CSS pur (barres avec `height: x%`, anneaux avec `conic-gradient`), sans bibliothèque.
- **Photos** : `Car.ImageUrl` cherche `wwwroot/images/cars/car_{id}.jpg|png|webp`.
