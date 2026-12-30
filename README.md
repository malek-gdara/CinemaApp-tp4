# CinemaApp — TP4

Application web **ASP.NET Core MVC (.NET 10)** de location de films réalisée dans le cadre du TP4 : architecture en couches, Repository générique, requêtes LINQ et ASP.NET Core Identity.

## Architecture

Le projet respecte le découplage **Controller → Service → Repository → DbContext** :

* `Controllers/` : contrôleurs MVC sans accès direct aux `DbContext`.
* `Services/` : logique métier et requêtes LINQ (syntaxe méthode).
* `Repositories/` : `IGenericRepository<T>`, `GenericRepository<T>`, `IMovieRepository` (EF Core) et `IReviewRepository` (MongoDB).
* `Data/` : contextes EF Core (`ApplicationDbContext`, `RentalDbContext`, `AppIdentityDbContext`).
* `Models/` & `ViewModels/` : entités métier, `ApplicationUser` et modèles de vue.
* `Areas/Identity/` : pages d'authentification scaffoldées (`Register`, `Login`, `Logout`).

## Technologies

* ASP.NET Core MVC (.NET 10)
* Entity Framework Core & SQLite (multi-`DbContext`)
* MongoDB (stockage des avis)
* ASP.NET Core Identity (rôles `Admin` et `Customer`, User Secrets)

## Lancement du projet

1. **Cloner le dépôt**

   ```bash
   git clone https://github.com/malek-gdara/CinemaApp-tp4.git
   cd CinemaApp-tp4
   ```

2. **Configurer le mot de passe administrateur (User Secrets)**

   ```bash
   dotnet user-secrets init
   dotnet user-secrets set "AdminSeed:Password" "VotreMotDePasse1!"
   ```

3. **Appliquer les migrations SQLite**

   ```bash
   dotnet ef database update --context ApplicationDbContext
   dotnet ef database update --context RentalDbContext
   dotnet ef database update --context AppIdentityDbContext
   ```

4. **Vérifier que MongoDB est démarré** sur `mongodb://localhost:27017`.

5. **Exécuter l'application**

   ```bash
   dotnet run
   ```