# CinemaApp — TP1, TP2 & TP3

Projet ASP.NET Core MVC (.NET 10) regroupant les TP1, TP2 et TP3 du module *Frameworks de développement*.

**Réalisé par :**
- Malek Gdara
- May Abbes
- Nouhe Jdidi
- Ameni Marzouki

## Concepts acquis
- **TP1 :** Architecture MVC (Model-View-Controller), routage conventionnel vs par attributs (contraintes et paramètres optionnels), passage de données multiples via `ViewModel` et création de vues Razor dynamiques.
- **TP2 :** Approche Code First avec Entity Framework Core (`DbContext`, `DbSet`, injection de dépendances), gestion des migrations, modélisation de relations 1-N, implémentation d'un CRUD complet sécurisé (`[ValidateAntiForgeryToken]`, `[Bind]`), tri dynamique et pagination.
- **TP3 :** Architecture multi-`DbContext` avec historiques de migrations séparés, chargement optimisé et lecture seule (`Include` vs `Select`, `AsNoTracking()`), gestion de la validation serveur (`ModelState`), *seed data* (`HasData` et fichier JSON), cohérence d'une opération répartie sur deux bases (`RentalService`) et intégration d'une base NoSQL (MongoDB) en complément du relationnel.

## Architecture & Bases de données
- **SQLite (via EF Core — 2 DbContext) :**
  - `ApplicationDbContext` (`CinemaDb.db`) : catalogue (`Movie`, `Genre`)
  - `RentalDbContext` (`RentalDb.db`) : location (`Customer`, `MembershipType`, `Rental`)
- **MongoDB :**
  - Base `CinemaReviewsDb` / collection `Reviews` : avis clients

## Prérequis
- .NET 10 SDK
- MongoDB local lancé sur `mongodb://localhost:27017`

## Lancement
> **Note :** Les bases de données SQLite (`CinemaDb.db` et `RentalDb.db`) sont déjà incluses et pré-remplies dans ce dépôt pour faciliter la correction.

1. Cloner le dépôt :
   ```bash
   git clone [https://github.com/malek-gdara/CinemaApp-tp1-tp2-tp3.git](https://github.com/malek-gdara/CinemaApp-tp1-tp2-tp3.git)
   cd CinemaApp-tp1-tp2-tp3