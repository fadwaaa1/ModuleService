# ModuleService

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet)
![MySQL](https://img.shields.io/badge/MySQL-8.x-4479A1?logo=mysql)
![ASP.NET Core](https://img.shields.io/badge/ASP.NET_Core-Web_API-512BD4?logo=dotnet)
![Ocelot](https://img.shields.io/badge/Ocelot-25.x-512BD4?logo=dotnet)

Solution backend pour une **plateforme de contenu pédagogique structuré** : niveaux, cours, chapitres, activités et prérequis. Elle inclut :

- un **chat IA** via Groq (SDK OpenAI .NET) : `POST /api/chat/send`
- une **génération de contenu par IA** via une API compatible Chat Completions : `POST /api/app/generate-content`
- un **API Gateway Ocelot** qui expose l'API sous `/gateway/*`
- un **EnseignementService** (rôle "commande" du TP microservices) qui appelle ModuleService (rôle "catalogue") avec **Polly** : Retry, Circuit Breaker, Timeout et Fallback

## Fonctionnalités

- CRUD hiérarchique du contenu pédagogique : `Niveau → Cours → Chapitre → Activité / Prérequis`
- Chat IA (Groq, modèle `llama-3.3-70b-versatile` par défaut)
- Génération de contenu par intelligence artificielle (endpoint dédié, prompt → texte)
- API documentée via Swagger (environnement `Development`)
- Persistance EF Core sur MySQL
- API Gateway Ocelot (projet `Gateway`) : `/gateway/{everything}` → `/api/{everything}`
- Résilience HTTP via **Polly** (API classique) dans `EnseignementService` : retry ×3, circuit breaker (5 échecs / 30 s), timeout 3 s, fallback 503
- Simulation de panne sur `GET /api/app/cours/{id}` (Development uniquement, via `Simulation:Mode`)

## Technologies

| Composant | Technologie |
|---|---|
| Framework | .NET 10 / ASP.NET Core |
| ORM | Entity Framework Core 10 |
| Base de données | MySQL (`Microting.EntityFrameworkCore.MySql`) |
| Chat IA | Package `OpenAI` (client `ChatClient`, endpoint Groq compatible OpenAI) |
| Génération IA | `HttpClient` typé (API compatible Chat Completions) |
| API Gateway | Ocelot 25 (`Gateway/ocelot.json`) |
| Résilience | Polly 8 + `Microsoft.Extensions.Http.Polly` (`EnseignementService`, API classique `Policy`/`IAsyncPolicy`) |
| Tests | xUnit (`EnseignementService.Tests`, faux `HttpMessageHandler`) |
| Documentation API | Swagger / Swashbuckle |
| Migrations BDD | EF Core Migrations |

## Architecture

```
Client → Gateway (Ocelot, :5071)
            ├─ /gateway/enseignement/* → EnseignementService (:5030) → Polly → ModuleService
            └─ /gateway/*             → ModuleService (:5028) → EF Core → MySQL
                                                     ↘ POST /api/chat/send → Groq (OpenAI-compatible)
```

La solution contient quatre projets :

| Projet | Rôle |
|---|---|
| `ModuleService` | API métier : contrôleurs, services, repositories, EF Core, chat IA, génération IA ("catalogue") |
| `Gateway` | Reverse proxy Ocelot : routes `/gateway/*` vers `ModuleService` et `EnseignementService` |
| `EnseignementService` | API appelante ("commande") : consomme `ModuleService` via `HttpClient` typé + policies Polly |
| `EnseignementService.Tests` | Tests xUnit des policies de résilience (faux `HttpMessageHandler`, sans MySQL) |

### ModuleService — architecture en couches

```
Controllers  →  Services  →  Repositories (Dao)  →  EF Core (ApplicationContext)  →  MySQL
```

| Dossier | Rôle |
|---|---|
| `Controllers/` | `AppController` (niveaux, contenu pédagogique, génération IA), `ChatController` (chat Groq). `WeatherForecastController` est un boilerplate par défaut, à supprimer. |
| `Models/` | `PromptRequest` (DTO du prompt IA). |
| `Services/` | `IService`/`AppService` (façade métier), `IAService` (client HTTP vers l'API LLM), `IAModel` (options IA). |
| `Repositories/` | `IDao`/`AppRepository`, CRUD EF Core sur les 5 entités, gestion des liens parent-enfant. |
| `Entities/` | `Niveau`, `Cours`, `Chapitre`, `Activites`, `Prerequis`. |
| `infra/` | `ApplicationContext` : `DbContext` EF Core. |
| `Migrations/` | Migrations EF Core. |

### Enregistrement des services (`ModuleService/Program.cs`)

- `ApplicationContext` configuré avec `UseMySql` (connection string `conn`)
- `IDao` → `AppRepository`, `IService` → `AppService` (scoped)
- `IAService` enregistré via `AddHttpClient` (timeout 120 s, options `IA`)
- `ChatClient` (OpenAI SDK) enregistré en **singleton** avec `Groq:Url`, `Groq:ApiKey`, `Groq:Model`
- Swagger activé uniquement en environnement `Development`

### Gateway (`Gateway/Program.cs`)

- Charge `ocelot.json` (`reloadOnChange: true`)
- `builder.Services.AddOcelot()` puis `await app.UseOcelot()` (pas `.Wait()`)
- Route prioritaire `/gateway/enseignement/{everything}` → `EnseignementService`, puis route générale `/gateway/{everything}` → `ModuleService`

### EnseignementService — résilience Polly

`EnseignementService` joue le rôle du service **appelant** (commande) : il consomme `ModuleService` (catalogue) via un `HttpClient` typé.

- `Services/CoursRemote.cs` : client typé enregistré avec `AddHttpClient`, `BaseAddress` = `ModuleService:BaseUrl`. La policy `IAsyncPolicy<HttpResponseMessage>` est **injectée** (pas de `AddPolicyHandler`, pour ne pas multiplier les tentatives).
- `Resilience/ResiliencePolicyFactory.cs` : construit la policy combinée `Policy.WrapAsync(fallback, retry, breaker, timeout)` (API classique Polly, pas `ResiliencePipeline`) :
  - **Retry** : 3 essais, attente `TimeSpan.FromSeconds(retryAttempt)`, sur 5xx / 408 / `HttpRequestException` / `TimeoutRejectedException` (jamais sur 404)
  - **Circuit Breaker** : ouverture après 5 échecs consécutifs, 30 s de pause
  - **Timeout** : 3 s par essai
  - **Fallback** : réponse `503` JSON `{"error":"Service temporairement indisponible. Réessayez plus tard."}`, y compris sur `BrokenCircuitException` ; un 404 reste un 404
- Chaque retry, fallback et changement d'état du circuit (ouvert / demi-ouvert / fermé) est journalisé.
- `Controllers/EnseignementController.cs` : `GET /api/enseignement/cours/{id}` → `{ status, content }`.

## Modèle de données

```mermaid
erDiagram
    Niveau ||--o{ Cours : contient
    Cours ||--o{ Chapitre : contient
    Chapitre ||--o{ Activites : contient
    Chapitre ||--o{ Prerequis : contient
```

**Relations :**

- `Niveau` possède une liste de `Cours` ; `Cours` référence son `Niveau` parent.
- `Cours` possède une liste de `Chapitre` ; `Chapitre` référence son `Cours` parent.
- `Chapitre` possède des `Activites` et des `Prerequis`.
- Les entités `Activites` et `Prerequis` référencent leur `Chapitre` parent.

> Remarque : la table EF est nommée `Modules` (`DbSet<Cours> Modules`) et l'entité `Cours` porte un champ `IdModule` — reliquat du renommage Module → Cours.

## API Endpoints

### ModuleService (direct)

Base URL : `http://localhost:5028` (profil `http`) ou `https://localhost:7147` (profil `https`).

#### Chat IA (Groq)

`POST /api/chat/send`

**Requête :**

```json
{
  "prompt": "Explique la différence entre HTTP et HTTPS en 3 points."
}
```

**Réponse `200 OK` :**

```json
{
  "model": "llama-3.3-70b-versatile",
  "response": "1. ..."
}
```

- `400` si `prompt` est vide/absent.
- `502` si l'API Groq renvoie une erreur.

> **Simulation de panne** (uniquement en `Development`, désactivée par défaut) : `GET /api/app/cours/{id}` peut renvoyer des erreurs pour tester la résilience. Voir `Simulation:Mode` dans la section Configuration.

#### Niveaux

| Méthode | Route | Description |
|---|---|---|
| GET | `/api/app/niveaux` | Liste tous les niveaux |
| GET | `/api/app/niveau/{id}` | Un niveau par ID |

#### Génération de contenu (IA compatible Chat Completions)

`POST /api/app/generate-content`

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

#### CRUD contenu pédagogique

| Entité | Méthodes / routes |
|---|---|
| Cours | `GET /api/app/cours`, `GET /api/app/cours/{id}`, `POST /api/app/cours/{niveauId}`, `PUT /api/app/cours/{id}`, `DELETE /api/app/cours/{id}` |
| Chapitres d'un cours | `GET /api/app/cours/{coursId}/chapitres` |
| Chapitre | `GET /api/app/chapitres/{id}`, `POST /api/app/cours/{coursId}/chapitres`, `PUT /api/app/chapitres/{id}`, `DELETE /api/app/chapitres/{id}` |
| Activités d'un chapitre | `GET /api/app/chapitres/{chapitreId}/activites` |
| Activité | `GET /api/app/activites/{id}`, `POST /api/app/chapitres/{chapitreId}/activites`, `PUT /api/app/activites/{id}`, `DELETE /api/app/activites/{id}` |
| Prérequis d'un chapitre | `GET /api/app/chapitres/{chapitreId}/prerequis` |
| Prérequis | `GET /api/app/prerequis/{id}`, `POST /api/app/chapitres/{chapitreId}/prerequis`, `PUT /api/app/prerequis/{id}`, `DELETE /api/app/prerequis/{id}` |

Les `POST` imbriqués lient automatiquement l'enfant à son parent (`niveauId`, `coursId` ou `chapitreId` dans la route).

### EnseignementService

Base URL : `http://localhost:5030` (profil `http`).

| Méthode | Route | Description |
|---|---|---|
| GET | `/api/enseignement/cours/{id}` | Appelle `GET /api/app/cours/{id}` sur ModuleService via Polly ; renvoie `{ "status": <code HTTP>, "content": "<corps>" }` |

En cas de panne de ModuleService, la policy retourne `503` avec le JSON de fallback après épuisement des retries (ou immédiatement si le circuit est ouvert).

### Gateway (Ocelot)

Base URL : `http://localhost:5071` (profil `http`) ou `https://localhost:7131` (profil `https`).

`ocelot.json` définit deux routes (ordre important, Ocelot matche dans l'ordre) :

1. `/gateway/enseignement/{everything}` → `http://localhost:5030/api/enseignement/{everything}` (**EnseignementService**, prioritaire)
2. `/gateway/{everything}` → `http://localhost:5028/api/{everything}` (**ModuleService**, catch-all)

Méthodes : `GET`, `POST`, `PUT`, `DELETE`.

Exemples :

- `GET http://localhost:5071/gateway/app/niveaux`
- `POST http://localhost:5071/gateway/chat/send`
- `GET http://localhost:5071/gateway/app/cours/1/chapitres`
- `GET http://localhost:5071/gateway/enseignement/cours/1`

> Si tu changes le port de `ModuleService`, mets à jour `DownstreamHostAndPorts.Port` dans `Gateway/ocelot.json`. Si tu changes le port du Gateway, mets à jour `GlobalConfiguration.BaseUrl`.

## Configuration

> ⚠️ `appsettings.json` contient des secrets (chaîne de connexion, clés API) et **ne doit jamais être commité**. Utilise `.gitignore` et/ou `dotnet user-secrets`.

### `ModuleService/appsettings.json`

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
    "ApiKey": "",
    "Model": "gpt-4o-mini"
  },
  "Groq": {
    "ApiKey": "",
    "Url": "https://api.groq.com/openai/v1",
    "Model": "llama-3.3-70b-versatile"
  },
  "Simulation": {
    "Mode": ""
  }
}
```

### Paramètres

| Clé | Description |
|---|---|
| `ConnectionStrings:conn` | Chaîne de connexion MySQL |
| `IA:Url` / `IA:ApiKey` / `IA:Model` | API compatible Chat Completions pour `/api/app/generate-content` |
| `Groq:Url` | Endpoint OpenAI-compatible Groq (`https://api.groq.com/openai/v1`) |
| `Groq:ApiKey` | Clé Groq — **à mettre dans User Secrets**, jamais en dur |
| `Groq:Model` | Modèle Groq (ex. `llama-3.3-70b-versatile`) |
| `Simulation:Mode` | Simulation de panne sur `GET /api/app/cours/{id}` — **Development uniquement**. Valeurs : `""`/absent = désactivé, `"Random"` = 500 si tirage pair (1-10 journalisé), `"Error"` = toujours 500, `"Delay"` = attente 5 s |

### `EnseignementService/appsettings.json`

```json
{
  "ModuleService": {
    "BaseUrl": "http://localhost:5028"
  },
  "Resilience": {
    "Retry": { "Count": 3 },
    "CircuitBreaker": { "FailureThreshold": 5, "DurationOfBreakSeconds": 30 },
    "Timeout": { "Seconds": 3 }
  }
}
```

| Clé | Description |
|---|---|
| `ModuleService:BaseUrl` | URL de base de ModuleService (catalogue) |
| `Resilience:Retry:Count` | Nombre de tentatives supplémentaires du Retry |
| `Resilience:CircuitBreaker:FailureThreshold` | Échecs consécutifs avant ouverture du circuit |
| `Resilience:CircuitBreaker:DurationOfBreakSeconds` | Durée d'ouverture du circuit (secondes) |
| `Resilience:Timeout:Seconds` | Timeout par essai (secondes) |

La configuration peut aussi être fournie via variables d'environnement ou `dotnet user-secrets` (le projet définit un `UserSecretsId`).

Exemple User Secrets (depuis `ModuleService/ModuleService`) :

```bash
dotnet user-secrets set "Groq:ApiKey" "gsk_VOTRE_CLE"
dotnet user-secrets set "IA:ApiKey" "VOTRE_CLE_IA"
```

### `Gateway/ocelot.json`

Deux routes (la route `enseignement` est déclarée en premier pour être prioritaire) :

```json
{
  "Routes": [
    {
      "UpstreamPathTemplate": "/gateway/enseignement/{everything}",
      "UpstreamHttpMethod": [ "Get", "Post", "Put", "Delete" ],
      "DownstreamPathTemplate": "/api/enseignement/{everything}",
      "DownstreamScheme": "http",
      "DownstreamHostAndPorts": [
        { "Host": "localhost", "Port": 5030 }
      ]
    },
    {
      "UpstreamPathTemplate": "/gateway/{everything}",
      "UpstreamHttpMethod": [ "Get", "Post", "Put", "Delete" ],
      "DownstreamPathTemplate": "/api/{everything}",
      "DownstreamScheme": "http",
      "DownstreamHostAndPorts": [
        { "Host": "localhost", "Port": 5028 }
      ]
    }
  ],
  "GlobalConfiguration": {
    "BaseUrl": "http://localhost:5071"
  }
}
```

## Installation et lancement

### Prérequis

- **.NET 10 SDK**
- **MySQL** (serveur local ou distant) avec une base de données dédiée
- **Entity Framework Core Tools** : `dotnet tool install --global dotnet-ef`
- Une **clé Groq** (pour `/api/chat/send`) et éventuellement une clé pour `/api/app/generate-content`

### Étapes

```bash
# 1. Cloner le dépôt
git clone <url-du-depot>
cd ModuleService          # racine de la solution (contient ModuleService.slnx)

# 2. Restaurer les dépendances
dotnet restore

# 3. Configurer les secrets
dotnet user-secrets set "ConnectionStrings:conn" "Server=localhost;Port=3306;Database=module_service;Uid=USER;Pwd=PASS;" --project ModuleService/ModuleService.csproj
dotnet user-secrets set "Groq:ApiKey" "gsk_VOTRE_CLE" --project ModuleService/ModuleService.csproj

# 4. Appliquer les migrations (depuis la racine)
dotnet ef database update --project ModuleService/ModuleService.csproj

# 5. Lancer l'API métier (terminal 1)
dotnet run --project ModuleService --launch-profile http
# → http://localhost:5028

# 6. Lancer le Gateway (terminal 3)
dotnet run --project Gateway --launch-profile http
# → http://localhost:5071

# 7. Lancer EnseignementService (terminal 4, optionnel pour tester la résilience)
dotnet run --project EnseignementService --launch-profile http
# → http://localhost:5030

# 8. Tests unitaires des policies de résilience (sans MySQL)
dotnet test EnseignementService.Tests
```

### Swagger

ModuleService (profil `http`) : `http://localhost:5028/swagger`.

Le Gateway n'expose pas Swagger ; teste-le avec les URLs `/gateway/...` ci-dessus.

## Structure du projet

```
ModuleService/                  # racine de la solution
├── ModuleService.slnx
├── ModuleService/
│   ├── Controllers/
│   │   ├── AppController.cs        # Niveaux + CRUD contenu + generate-content
│   │   ├── ChatController.cs       # POST /api/chat/send (Groq)
│   │   └── WeatherForecastController.cs  # Boilerplate (à supprimer)
│   ├── Entities/
│   │   ├── Niveau.cs
│   │   ├── Cours.cs
│   │   ├── Chapitre.cs
│   │   ├── Activities.cs
│   │   └── Prerequis.cs
│   ├── Models/
│   │   └── PromptRequest.cs
│   ├── infra/
│   │   └── ApplicationContext.cs
│   ├── Migrations/
│   ├── Repositories/
│   │   ├── IDao.cs
│   │   └── AppRepository.cs
│   ├── Services/
│   │   ├── IService.cs
│   │   ├── AppService.cs
│   │   ├── IAService.cs
│   │   └── IAModel.cs
│   ├── Program.cs
│   ├── ModuleService.csproj
│   └── appsettings.json           # ⚠️ Non versionné (secrets)
├── Gateway/
│   ├── Program.cs                 # AddJsonFile(ocelot.json) + AddOcelot + UseOcelot
│   ├── ocelot.json                # /gateway/enseignement/* → :5030, /gateway/* → :5028
│   ├── Gateway.csproj
│   └── Properties/launchSettings.json
├── EnseignementService/
│   ├── Controllers/
│   │   └── EnseignementController.cs  # GET /api/enseignement/cours/{id}
│   ├── Resilience/
│   │   └── ResiliencePolicyFactory.cs # WrapAsync(fallback, retry, breaker, timeout)
│   ├── Services/
│   │   └── CoursRemote.cs         # HttpClient typé + policy injectée
│   ├── Program.cs                 # AddHttpClient + AddSingleton<IAsyncPolicy<HttpResponseMessage>>
│   ├── EnseignementService.csproj # Polly + Microsoft.Extensions.Http.Polly
│   └── appsettings.json           # ModuleService:BaseUrl + section Resilience
└── EnseignementService.Tests/
    ├── ResilienceTests.cs         # xUnit + faux HttpMessageHandler (5 tests)
    └── EnseignementService.Tests.csproj
```

## Points d'amélioration / Roadmap

- [x] Exposer le CRUD complet des cours, chapitres, activités et prérequis
- [x] API Gateway Ocelot avec routes ModuleService et EnseignementService
- [x] Résilience Polly (retry, circuit breaker, timeout, fallback) sur l'appel ModuleService
- [x] Simulation de panne sur `GET /api/app/cours/{id}` (Development, `Simulation:Mode`)
- [x] Tests unitaires des policies de résilience (xUnit, sans MySQL)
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
