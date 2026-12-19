# CinemaApp — TP4 (Architecture en couches, LINQ & Identity)

Projet ASP.NET Core MVC (.NET 10) avec **SQLite** (multi-`DbContext`), **MongoDB** et **ASP.NET Core Identity**.

> **⚠️ Deadline : DEMAIN** — Ce guide explique **étape par étape** ce que chaque membre doit faire, dans quel ordre, et comment gérer sa propre **Pull Request (PR)** sur GitHub pour éviter tout conflit.

## 1. Étape commune à faire PAR TOUT LE MONDE en premier (5 min)

Avant de coder, chaque membre fait ceci sur son PC :

1. **Cloner le dépôt et entrer dans le dossier :**

   ```bash
   git clone https://github.com/malek-gdara/CinemaApp-tp4.git
   cd CinemaApp-tp4
   ```

2. **Créer les bases SQLite en local** *(les fichiers `.db` sont ignorés par Git, chacun a les siens)* :

   ```bash
   dotnet ef database update --context ApplicationDbContext
   dotnet ef database update --context RentalDbContext
   ```

3. **Vérifier que MongoDB est lancé** en local sur `mongodb://localhost:27017`.

4. **Vérifier que le projet démarre :**

   ```bash
   dotnet run
   ```

5. **Choisir son rôle** (`MEMBRE 1`, `MEMBRE 2`, `MEMBRE 3` ou `MEMBRE 4`) et prévenir le groupe.

## 2. Comment gérer TA propre Pull Request (PR) et merger

**Règle d'or :** Personne ne fait `git push` directement sur `main`. Tout passe par une branche et une **Pull Request** sur GitHub. **Chacun ouvre et merge sa propre PR** s'il n'y a pas de conflit.

### Pour envoyer et merger ton travail (à la fin de ta tâche) :

```bash
git add .
git commit -m "TP4: description claire de ce que j'ai fait"
git push -u origin feat/nom-de-ta-branche
```

1. Va sur la page GitHub du dépôt : un bandeau jaune apparaît avec le bouton **Compare & pull request** → clique dessus.
2. Vérifie que c'est bien : `base: main` ← `compare: feat/nom-de-ta-branche`.
3. Clique sur **Create pull request**.
4. **S'il n'y a aucun conflit (bouton vert)** : clique toi-même sur **Merge pull request** → **Confirm merge**.
5. **S'il y a un conflit** : ne force rien, récupère `main` en local (commandes ci-dessous), résous le conflit puis refais `git push`.
6. Préviens le groupe sur WhatsApp/Discord : *« J'ai mergé ma PR, `main` est à jour, vous pouvez faire `git pull origin main` ! »*

### Pour récupérer le travail déjà mergé par un autre membre :

```bash
git checkout main
git pull origin main
git checkout feat/nom-de-ta-branche
git merge main
```

*(S'il y a un conflit dans `Program.cs`, gardez les deux blocs de code et enlevez les marqueurs `<<<<<<<`, `=======`, `>>>>>>>`, puis faites `dotnet build` pour vérifier que tout compile.)*

## 3. Ordre de passage exact (qui passe avant qui ?)

Pour éviter que quelqu'un soit bloqué ou crée des conflits, respectez cet ordre :

1. **ÉTAPE 1 (en parallèle) :**
   * **MEMBRE 1** commence et **merge sa PR en 1er** (`feat/repositories`).
   * **MEMBRE 3** commence **en même temps** (`feat/identity-auth`), car il touche des fichiers Identity séparés.
2. **ÉTAPE 2 :**
   * Dès que **MEMBRE 1** a mergé → **MEMBRE 2** récupère `main`, code avec les Repositories, puis **merge sa PR en 2e** (`feat/services-linq`).
   * **MEMBRE 3** termine et **merge sa PR en 3e** (`feat/identity-auth`).
3. **ÉTAPE 3 :**
   * Dès que **MEMBRE 2 et 3** ont mergé → **MEMBRE 4** récupère `main`, finalise `Rental`, sécurité & concurrence, et **merge sa PR en 4e** (`feat/rental-security`).
4. **ÉTAPE 4 (Finale) :**
   * Tout le monde fait `git checkout main && git pull origin main`.
   * **MEMBRE 4** exécute les **8 scénarios de la Partie III** et prend les captures.
   * Tous assemblent le **compte rendu PDF** (Q1 à Q11 + SQL + captures + section « Ce qui n'a pas marché »).

## 4. Guide détaillé par membre

### 🔹 MEMBRE 1 — Repositories (`feat/repositories`) — *Merge en 1er*

1. **Créer la branche :**
   ```bash
   git checkout main
   git pull origin main
   git checkout -b feat/repositories
   ```
2. **Ce que tu dois coder (uniquement dans `Repositories/` + un bloc dans `Program.cs`) :**
   * Créer `IGenericRepository<T>` (`GetAllAsync`, `GetByIdAsync`, `FindAsync`, `AddAsync`, `Update`, `Remove`, `Query()`).
   * Implémenter `GenericRepository<T>`.
   * L'enregistrer dans `Program.cs` (dans un bloc commenté `// --- Repositories ---`), observer puis corriger l'`InvalidOperationException` liée aux deux `DbContext`.
   * Créer `IMovieRepository` / `MovieRepository` (`GetByGenreAsync`, `GetAvailableAsync` avec `Include` du `Genre`).
   * Créer `IReviewRepository` / `ReviewRepository` pour MongoDB (**sans** hériter de `IGenericRepository<T>`).
3. **Tester :** `dotnet build` doit passer sans erreur.
4. **Rédiger pour le PDF :** réponses **Q1, Q2, Q3** + 1–2 lignes sur un blocage rencontré et sa solution.
5. **Envoyer et merger :** `git add .`, `git commit`, `git push -u origin feat/repositories`, puis **ouvre ta Pull Request sur GitHub et merge-la toi-même** (s'il n'y a pas de conflit). Préviens le groupe.

### 🔹 MEMBRE 2 — Services & LINQ (`feat/services-linq`) — *Merge en 2e*

1. **Attendre que MEMBRE 1 ait mergé**, puis créer la branche à partir de `main` à jour :
   ```bash
   git checkout main
   git pull origin main
   git checkout -b feat/services-linq
   ```
2. **Ce que tu dois coder (dans `Services/`, `ViewModels/`, et contrôleurs concernés) :**
   * Créer/compléter `IMovieService` / `MovieService` et `IRentalService` / `RentalService` en syntaxe méthode (*dot notation*).
   * Écrire les **4 requêtes de base (I.4)** et les **8 requêtes avancées (I.5, n°5 à 12)**.
   * Implémenter `GetRentalHistoryAsync(customerId)` (traversée des 2 contextes sans N+1).
   * Vérifier que les contrôleurs n'utilisent plus de `DbContext` directement (uniquement les Services).
   * Enregistrer les services dans `Program.cs` (dans un bloc commenté `// --- Services ---`).
3. **Tester :** `dotnet build` et tester l'affichage des pages concernées.
4. **Rédiger pour le PDF :** SQL généré via `ToQueryString()` pour la requête n°4 (avec `Skip/Take`) vs version avec `ToList()` trop tôt, + réponses **Q4 et Q5** (*captive dependency*) + 1–2 lignes sur un blocage rencontré.
5. **Envoyer et merger :** `git add .`, `git commit`, `git push -u origin feat/services-linq`, puis **ouvre ta Pull Request sur GitHub et merge-la toi-même** (s'il n'y a pas de conflit). Préviens le groupe.

### 🔹 MEMBRE 3 — Identity & Autorisations (`feat/identity-auth`) — *Merge en 3e*

1. **Peut commencer tout de suite en parallèle de MEMBRE 1 :**
   ```bash
   git checkout main
   git pull origin main
   git checkout -b feat/identity-auth
   ```
2. **Ce que tu dois coder (dans `Data/`, `Models/`, `Areas/Identity/`, `UserManagement`) :**
   * Créer `ApplicationUser : IdentityUser` (`City`, `CustomerId`) et `AppIdentityDbContext`.
   * Configurer Identity dans `Program.cs` (bloc commenté `// --- Identity ---` : `AddDefaultIdentity`, `AddRoles<IdentityRole>`, `AddRazorPages`, politique mot de passe, `UseAuthentication()` avant `UseAuthorization()`, `MapRazorPages()`).
   * Créer et appliquer la migration Identity :
     ```bash
     dotnet ef migrations add InitialIdentity --context AppIdentityDbContext
     dotnet ef database update --context AppIdentityDbContext
     ```
   * Configurer **User Secrets** pour le mot de passe Admin (jamais en dur dans le code) :
     ```bash
     dotnet user-secrets init
     dotnet user-secrets set "AdminSeed:Password" "Admin123!"
     ```
   * Scaffolder `Register`, `Login`, `Logout`, ajouter `City` au formulaire d'inscription et créer automatiquement le `Customer` lié.
   * Seed au démarrage : rôles `Admin` et `Customer` + compte Admin (mot de passe lu via User Secrets).
   * Créer `UserManagement` (rôle `Admin` : e-mail + ville via `UserManager`) et poser `[AllowAnonymous]` / `[Authorize(Roles = "Admin")]`.
3. **Avant d'ouvrir ta PR :** récupère les derniers changements de `main` (`git checkout main && git pull origin main`, puis `git checkout feat/identity-auth && git merge main`) et vérifie que `dotnet build` passe.
4. **Rédiger pour le PDF :** réponses **Q6, Q7** (test d'inversion middleware), **capture des tables `AspNet*` + colonne `City`**, **Q8, Q9** + 1–2 lignes sur un blocage rencontré.
5. **Envoyer et merger :** `git add .`, `git commit`, `git push -u origin feat/identity-auth`, puis **ouvre ta Pull Request sur GitHub et merge-la toi-même** (s'il n'y a pas de conflit).
6. **Message à envoyer au groupe après ton merge :** rappeler aux autres de lancer `dotnet ef database update --context AppIdentityDbContext` et `dotnet user-secrets set "AdminSeed:Password" "Admin123!"`.

### 🔹 MEMBRE 4 — Location, Concurrence & Tests finaux (`feat/rental-security`) — *Merge en 4e*

1. **Attendre que MEMBRE 2 et MEMBRE 3 aient mergé**, puis récupérer `main` et mettre à jour ta base Identity :
   ```bash
   git checkout main
   git pull origin main
   dotnet ef database update --context AppIdentityDbContext
   dotnet user-secrets init
   dotnet user-secrets set "AdminSeed:Password" "Admin123!"
   git checkout -b feat/rental-security
   ```
2. **Ce que tu dois coder (`Controllers/RentalController.cs`, vues `Rental/`, `Movie`) :**
   * Implémenter `POST /Rental/Louer/{movieId}` (`[Authorize]`, `[ValidateAntiForgeryToken]`, `_userManager.GetUserId(User)`, vérif `IsAvailable`, création `Rental`, `IsAvailable = false`, redirection `MesLocations`).
   * Implémenter `MesLocations` (uniquement les locations de l'utilisateur connecté).
   * Ajouter la protection concurrence (`[ConcurrencyCheck]` ou `RowVersion`) sur `Movie` + gestion de `DbUpdateConcurrencyException`, puis migrer :
     ```bash
     dotnet ef migrations add AddMovieConcurrency --context ApplicationDbContext
     dotnet ef database update --context ApplicationDbContext
     ```
   * Ajouter `Details(int id)` d'une location, constater la faille, puis la corriger (contrôle de propriété côté service).
3. **Tester :** `dotnet build` et tester le scénario de location.
4. **Envoyer et merger :** `git add .`, `git commit`, `git push -u origin feat/rental-security`, puis **ouvre ta Pull Request sur GitHub et merge-la toi-même** (s'il n'y a pas de conflit). Préviens le groupe.
5. **Tests finaux (après merge) :** dérouler et capturer les **8 scénarios (Partie III)** sur l'application complète.
6. **Rédiger pour le PDF :** réponses **Q10, Q11** (vulnérabilité **IDOR**) + **captures des 8 scénarios** + 1–2 lignes sur un blocage rencontré.

## 5. Planning express (Deadline : DEMAIN)

| Moment | Action | Responsable |
| :--- | :--- | :--- |
| **Aujourd'hui — Maintenant** | Clonage, migrations locales, choix des rôles | Tous |
| **Aujourd'hui — Fin d'après-midi** | Code + PR + Merge `feat/repositories` | **MEMBRE 1** |
| **Aujourd'hui — En parallèle** | Avancer sur `feat/identity-auth` | **MEMBRE 3** |
| **Aujourd'hui — Soirée** | Pull `main`, code + PR + Merge `feat/services-linq` | **MEMBRE 2** |
| **Aujourd'hui — Soirée** | Merge `main`, PR + Merge `feat/identity-auth` | **MEMBRE 3** |
| **Demain matin** | Pull `main`, code + PR + Merge `feat/rental-security` | **MEMBRE 4** |
| **Demain fin de matinée** | Captures des **8 scénarios (Partie III)** | **MEMBRE 4** |
| **Demain après-midi** | Assemblage du PDF (Q1→Q11, SQL, captures, difficultés) et rendu final | Tous |