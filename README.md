# ModuleService

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet)
![MySQL](https://img.shields.io/badge/MySQL-8.x-4479A1?logo=mysql)
![ASP.NET Core](https://img.shields.io/badge/ASP.NET_Core-Web_API-512BD4?logo=dotnet)

API REST backend pour une **plateforme de contenu pédagogique structuré** : niveaux, cours, chapitres, activités et prérequis. Le service intègre également une **génération de contenu par IA** via une API compatible Chat Completions (format OpenAI).

## Fonctionnalités

- Gestion hiérarchique du contenu pédagogique : `Niveau → Cours → Chapitre → Activité / Prérequis`
- Génération de contenu par intelligence artificielle (endpoint dédié, prompt → texte)
- API documentée via Swagger (en environnement de développement)
- Persistance des données avec Entity Framework Core sur MySQL

## Technologies

| Composant | Technologie |
|---|---|
| Framework | .NET 10 / ASP.NET Core |
| ORM | Entity Framework Core 10 |
| Base de données | MySQL (`Microting.EntityFrameworkCore.MySql`) |
| Documentation API | Swagger / Swashbuckle |
| Client IA | `HttpClient` typé (API compatible Chat Completions) |
| Migrations BDD | EF Core Migrations |

## Architecture

Le projet suit une architecture **en couches** avec injection de dépendances :

```
Controllers  →  Services  →  Repositories (Dao)  →  EF Core (ApplicationContext)  →  MySQL
```

| Dossier | Rôle |
|---|---|
| `Controllers/` | Expose les endpoints HTTP (`AppController`). `WeatherForecastController` est un boilerplate par défaut, à supprimer. |
| `Services/` | Couche métier : `IService`/`AppService` (façade déléguant au DAO + appel IA), `IAService` (client HTTP vers l'API LLM), `IAModel` (options de configuration IA). |
| `Repositories/` | Couche d'accès aux données : `IDao`/`AppRepository`, CRUD EF Core sur les 5 entités, gestion manuelle des liens parent-enfant. |
| `Entities/` | Modèle de domaine : `Niveau`, `Cours`, `Chapitre`, `Activites`, `Prerequis`. |
| `infra/` | `ApplicationContext` : `DbContext` EF Core exposant les `DbSet` des entités. |
| `Migrations/` | Migrations EF Core (init DB, ajout `contenu`, renommage Module → Cours). |

### Enregistrement des services (`Program.cs`)

- `ApplicationContext` configuré avec `UseMySql` (connection string `conn`)
- `IDao` → `AppRepository`, `IService` → `AppService` (scoped)
- `IAService` enregistré via `AddHttpClient` (timeout 120 s, options `IA` depuis la configuration)
- Swagger activé uniquement en environnement `Development`

## Modèle de données

```mermaid
erDiagram
    Niveau ||--o{ Cours : contient
    Cours ||--o{ Chapitre : contient
    Chapitre ||--o{ Activites : contient
    Chapitre ||--o{ Prerequis : contient

    Niveau {
        long Id
        string Nom
        string Description
    }
    Cours {
        long Id
        string Nom
        string Description
        long IdModule
    }
    Chapitre {
        long Id
        string Nom
        string Description
        string Contenu
    }
    Activites {
        long Id
        string Nom
        string Description
        string Type
        string Contenu
    }
    Prerequis {
        long Id
        string Nom
        string Description
        string Contenu
    }
```

**Relations :**

- `Niveau` possède une liste de `Cours` ; `Cours` référence son `Niveau` parent.
- `Cours` possède une liste de `Chapitre` ; `Chapitre` référence son `Cours` parent.
- `Chapitre` possède des `Activites` et des `Prerequis` (relations un-à-plusieurs).
- Les entités `Activites` et `Prerequis` référencent leur `Chapitre` parent.

> Remarque : la table EF est nommée `Modules` (`DbSet<Cours> Modules`) et l'entité `Cours` porte un champ `IdModule` — reliquat du renommage Module → Cours.

## API Endpoints

Base URL : `/api/app`

### `GET /api/app/niveaux`

Retourne la liste de tous les niveaux.

**Réponse `200 OK` :**

```json
[
  {
    "id": 1,
    "nom": "Licence",
    "description": "Niveau licence",
    "cours": []
  }
]
```

### `GET /api/app/niveau/{id}`

Retourne un niveau par son identifiant.

**Réponse `200 OK` :**

```json
{
  "id": 1,
  "nom": "Licence",
  "description": "Niveau licence",
  "cours": []
}
```

**Réponse `404 Not Found` :**

```json
"Le niveau avec l'ID 99 n'existe pas."
```

### `POST /api/app/generate-content`

Génère du contenu via l'API IA à partir d'un prompt.

**Requête :**

```json
{
  "prompt": "Rédige un chapitre d'introduction à la programmation Python"
}
```

**Réponse `200 OK` :**

```json
{
  "content": "Voici une introduction à la programmation Python..."
}
```

**Réponse `400 Bad Request` :** si `prompt` est vide ou absent.

> Le CRUD complet des cours, chapitres, activités et prérequis est implémenté dans `IService`/`IDao` mais n'est pas encore exposé par le controller.

## Configuration

> ⚠️ `appsettings.json` contient des secrets (chaîne de connexion, clé API) et **ne doit jamais être commité**. Ajoutez-le au `.gitignore` si ce n'est pas déjà fait.

Le fichier `appsettings.json` n'est pas versionné. Créez-le à partir du modèle suivant (aucune valeur réelle) :

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*",
  "ConnectionStrings": {
    "conn": "Server=localhost;Port=3306;Database=module_service;Uid=VOTRE_USER;Pwd=VOTRE_MOT_DE_PASSE;"
  },
  "IA": {
    "Url": "https://api.openai.com/v1",
    "ApiKey": "VOTRE_CLE_API",
    "Model": "gpt-4o-mini"
  }
}
```

### Paramètres

| Clé | Description |
|---|---|
| `ConnectionStrings:conn` | Chaîne de connexion MySQL (serveur, port, base, utilisateur, mot de passe) |
| `IA:Url` | URL de base de l'API compatible Chat Completions (ex. `https://api.openai.com/v1`) |
| `IA:ApiKey` | Clé API du fournisseur LLM (envoyée en `Authorization: Bearer`) |
| `IA:Model` | Nom du modèle à utiliser (ex. `gpt-4o-mini`) |

La configuration IA peut aussi être fournie via des variables d'environnement ou `dotnet user-secrets` (le projet définit un `UserSecretsId`).

## Installation et lancement

### Prérequis

- **.NET 10 SDK**
- **MySQL** (serveur local ou distant) avec une base de données dédiée
- **Entity Framework Core Tools** (pour les migrations) : `dotnet tool install --global dotnet-ef`

### Étapes

```bash
# 1. Cloner le dépôt
git clone <url-du-depot>
cd ModuleService

# 2. Restaurer les dépendances
dotnet restore

# 3. Créer appsettings.json à partir du modèle ci-dessus et le configurer
#    (connection string MySQL + section IA)

# 4. Appliquer les migrations pour créer le schéma de la base
dotnet ef database update

# 5. Lancer l'application
dotnet run
```

L'API écoute par défaut sur `http://localhost:5xxx` / `https://localhost:7xxx` (voir `launchSettings.json`).

### Swagger

En environnement `Development`, la documentation interactive est disponible à :

```
https://localhost:<port>/swagger
```

## Structure du projet

```
ModuleService/
├── Controllers/
│   ├── AppController.cs              # Endpoints niveaux + génération IA
│   └── WeatherForecastController.cs  # Boilerplate (à supprimer)
├── Entities/
│   ├── Niveau.cs
│   ├── Cours.cs
│   ├── Chapitre.cs
│   ├── Activites.cs
│   └── Prerequis.cs
├── infra/
│   └── ApplicationContext.cs         # DbContext EF Core (DbSet)
├── Migrations/                       # Migrations EF Core
├── Repositories/
│   ├── IDao.cs                       # Interface d'accès aux données
│   └── AppRepository.cs              # Implémentation CRUD EF Core
├── Services/
│   ├── IService.cs                   # Interface métier
│   ├── AppService.cs                 # Façade métier + appel IA
│   ├── IAService.cs                  # Client HTTP vers l'API LLM
│   └── IAModel.cs                    # Options IA (Url, ApiKey, Model)
├── Program.cs                        # Point d'entrée, DI, Swagger
├── ModuleService.csproj
├── ModuleService.http                # Requêtes HTTP de test
├── appsettings.json                  # ⚠️ Non versionné (secrets)
├── appsettings.Development.json
└── README.md
```

## Points d'amélioration / Roadmap

- [ ] Exposer le CRUD complet des cours, chapitres, activités et prérequis dans `AppController` (déjà implémenté dans `IService`/`IDao`)
- [ ] Ajouter des DTO et une validation des entrées (aujourd'hui les entités EF sont exposées directement)
- [ ] Harmoniser le nommage : `Cours` vs `Modules` (DbSet), `IdModule`, paramètres `idm`/`idc`/`idn`
- [ ] Ajouter l'authentification / autorisation (JWT, rôles)
- [ ] Supprimer `WeatherForecastController` et `WeatherForecast.cs` (boilerplate)
- [ ] Ajouter des tests unitaires et d'intégration
- [ ] Gestion d'erreurs centralisée (middleware) et logging structuré
- [ ] Pagination et filtrage sur les endpoints de liste

## Licence

<!-- TODO: choisir une licence, ex. MIT -->
Ce projet est sous licence **[À DÉFINIR]**. Tous droits réservés sauf mention contraire.
