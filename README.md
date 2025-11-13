# AuthZ Testing Platform

Plateforme de test pour l'audit des failles de sécurité liées à l'authentification (AuthN) et l'autorisation (AuthZ).

## Description

Ce projet ASP.NET Core MVC permet de tester différents niveaux d'autorisation :
- Pages publiques (accessibles à tous)
- Pages authentifiées (nécessitent une connexion)
- Pages protégées par rôle (Admin uniquement)
- Pages protégées par Policy basée sur les Claims

## Prérequis

- .NET 8.0 SDK ou supérieur
- Visual Studio 2022 Community (ou tout autre IDE compatible)

## Installation

1. Clonez ou téléchargez ce projet
2. Ouvrez le projet dans Visual Studio ou votre IDE
3. Restaurez les packages NuGet :
   ```bash
   dotnet restore
   ```

## Configuration

Le projet utilise SQLite comme base de données. La base de données sera créée automatiquement au premier lancement.

## Comptes de test

Deux comptes sont créés automatiquement au démarrage de l'application :

- **Admin** :
  - Email : `admin@test.com`
  - Mot de passe : `SecureP@ssword123!`
  - Rôle : Admin
  - Claims : Anciennete = 25, Department = Finance

- **Utilisateur Standard** :
  - Email : `user@test.com`
  - Mot de passe : `UserP@ssword456!`
  - Rôle : Standard
  - Claims : Anciennete = 5

## Pages de test

1. **Page Publique** (`/Access/Public`)
   - Accessible à tous, même sans authentification

2. **Page Authentifiée** (`/Access/AuthenticatedOnly`)
   - Nécessite une connexion (n'importe quel utilisateur authentifié)

3. **Page Admin** (`/Access/AdminOnly`)
   - Réservée aux utilisateurs avec le rôle "Admin"

4. **Page Policy Secured** (`/Access/PolicySecured`)
   - Protégée par une Policy basée sur les Claims
   - Nécessite le Claim "Anciennete" avec la valeur "25"
   - Seul l'utilisateur admin peut y accéder

## Exécution

1. Lancez l'application avec Visual Studio (F5) ou en ligne de commande :
   ```bash
   dotnet run
   ```

2. L'application sera accessible à l'adresse : `https://localhost:5001` ou `http://localhost:5000`

3. Les comptes de test sont créés automatiquement au premier démarrage

## Structure du projet

```
AuthZ_Testing_Platform/
├── Areas/
│   └── Identity/
│       └── Pages/
│           └── Account/          # Pages de connexion/inscription
├── Controllers/
│   ├── AccessController.cs      # Contrôleur de test des autorisations
│   └── HomeController.cs         # Contrôleur principal
├── Data/
│   ├── ApplicationDbContext.cs   # Contexte Entity Framework
│   └── Seeder.cs                 # Initialisation des rôles et utilisateurs
├── Views/
│   ├── Access/                   # Vues pour les tests d'autorisation
│   ├── Home/                     # Vues principales
│   └── Shared/                   # Layout et composants partagés
├── wwwroot/                      # Fichiers statiques (CSS, JS)
├── Program.cs                    # Configuration de l'application
└── appsettings.json             # Configuration
```

## Notes importantes

- La base de données SQLite (`authz_testing.db`) sera créée automatiquement dans le répertoire du projet
- Les migrations Entity Framework sont appliquées automatiquement au démarrage
- Le seeding des rôles et utilisateurs se fait également au démarrage

## Tests d'autorisation

Pour tester les différents niveaux d'autorisation :

1. Accédez à `/Access/Public` sans être connecté → ✅ Devrait fonctionner
2. Accédez à `/Access/AuthenticatedOnly` sans être connecté → ❌ Redirection vers la page de connexion
3. Connectez-vous avec `user@test.com` et accédez à `/Access/AdminOnly` → ❌ Accès refusé
4. Connectez-vous avec `admin@test.com` et accédez à `/Access/AdminOnly` → ✅ Devrait fonctionner
5. Connectez-vous avec `admin@test.com` et accédez à `/Access/PolicySecured` → ✅ Devrait fonctionner
6. Connectez-vous avec `user@test.com` et accédez à `/Access/PolicySecured` → ❌ Accès refusé (Claim Anciennete = 5 au lieu de 25)

