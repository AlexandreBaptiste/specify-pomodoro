# 🍅 Pomodoro Timer — Full-Stack Application

## Disclaimer

Ce projet a été réalisé dans le cadre d'une formation Copilot avec Adrien [![GitHub](https://img.shields.io/badge/GitHub-Repository-blue?logo=github)](https://github.com/aperraudeau)

## ℹ️ Description du projet

Application web de minuteur Pomodoro complète avec authentification utilisateur, suivi des sessions et personnalisation des paramètres.

### Stack technique

| Couche | Technologie | Version |
|--------|------------|---------|
| **Backend** | ASP.NET Core Web API | .NET 9.0 |
| **Frontend** | Vue 3 + TypeScript + Vite | Vue 3.5, Vite 7 |
| **Base de données** | SQL Server (Azure SQL) | — |
| **ORM** | Dapper (micro-ORM, SQL brut) | 2.1.66 |
| **Authentification** | JWT Bearer (HMAC-SHA256) | — |
| **UI** | Tailwind CSS 4 + Radix Vue | — |
| **State Management** | Pinia 3 | — |
| **Déploiement** | Azure App Service (backend) + Azure Static Web Apps (frontend) | — |

### Fonctionnalités

- **Minuteur Pomodoro** : modes Focus / Pause courte / Pause longue avec progression visuelle
- **Authentification** : inscription/connexion par nom d'utilisateur + PIN (6 chiffres), support mode invité
- **Sessions** : enregistrement et historique des sessions Pomodoro (types : `pomodoro`, `short_break`, `long_break`)
- **Paramètres utilisateur** : durées personnalisables, thèmes (couleurs), sons de notification, démarrage automatique
- **Suppression de compte** : suppression complète du compte avec confirmation par PIN, modale accessible (Escape, focus trap, aria), suppression en cascade de toutes les données associées
- **Statistiques** : endpoints définis mais **non implémentés** (`StatsController` retourne des stubs vides)
- **Classement** : business objects définis (`RankingEntry`, `Pagination`) mais **non implémenté**

### Architecture

```
┌──────────────────┐     HTTP/REST      ┌──────────────────────┐     Dapper/SQL     ┌─────────────┐
│   Vue 3 SPA      │ ◄──────────────► │  ASP.NET Core 9 API   │ ◄──────────────► │  SQL Server  │
│   (Port 5000)    │    Axios + JWT     │    (Port 5173)        │                    │  (Azure SQL) │
└──────────────────┘                    └──────────────────────┘                    └─────────────┘
```

### Endpoints API

| Méthode | Route | Auth | Description |
|---------|-------|------|-------------|
| `POST` | `/api/auth/register` | Non | Inscription (username + pin 6 chiffres) |
| `POST` | `/api/auth/login` | Non | Connexion, retourne JWT |
| `GET` | `/api/sessions` | JWT | Historique des sessions (filtres : `startDate`, `endDate`, `limit`) |
| `POST` | `/api/sessions` | JWT | Enregistrer une session complétée |
| `GET` | `/api/settings` | JWT | Récupérer les paramètres utilisateur |
| `POST` | `/api/settings` | JWT | Sauvegarder les paramètres |
| `DELETE` | `/api/auth/account` | JWT | Supprimer le compte (PIN requis, suppression en cascade) |
| `GET` | `/api/stats/summary` | JWT | ⚠️ Stub — non implémenté |
| `GET` | `/api/stats/ranking` | JWT | ⚠️ Stub — non implémenté |

---

## 🔧 Guide d'installation des dépendances

### Prérequis système

- **[.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)** — pour le backend
- **[Node.js](https://nodejs.org/)** (v18+) — pour le frontend
- **SQL Server** — instance locale ou Azure SQL (chaîne de connexion à configurer)
- **VS Code** (recommandé) avec l'extension C# Dev Kit

### Installation du backend

```bash
cd backend/PomodoroTimer.Api
dotnet restore
```

**Packages NuGet installés automatiquement :**

| Package | Usage |
|---------|-------|
| `Microsoft.AspNetCore.Authentication.JwtBearer` 9.0.11 | Authentification JWT |
| `Dapper` 2.1.66 | Micro-ORM pour accès SQL |
| `Microsoft.Data.SqlClient` 6.1.3 | Connecteur SQL Server |
| `BCrypt.Net-Next` 4.0.3 | Hachage des PINs |
| `System.IdentityModel.Tokens.Jwt` 8.14.0 | Génération/validation des tokens JWT |
| `Swashbuckle.AspNetCore` 9.0.6 | Documentation Swagger/OpenAPI |

### Installation du frontend

```bash
cd frontend
npm install
```

### Configuration de la base de données

Exécuter les scripts SQL dans l'ordre sur votre instance SQL Server :

```bash
# 1. Créer la table users
sql/tables/01_users.sql

# 2. Créer la table user_settings (FK vers users, CASCADE delete)
sql/tables/02_user_settings.sql

# 3. Créer la table pomodoro_sessions (FK vers users, CASCADE delete)
sql/tables/03_pomodoro_sessions.sql
```

### Configuration de l'application

Modifier `backend/PomodoroTimer.Api/appsettings.json` :

```json
{
  "ConnectionStrings": {
    "DatabaseConnectionString": "Server=<votre-serveur>;Initial Catalog=pomodoro_db;User ID=<user>;Password=<password>;..."
  },
  "JwtSecret": "<clé-secrète-minimum-32-caractères>",
  "AllowedOrigins": [
    "http://localhost:5000"
  ]
}
```

Pour le frontend, créer un fichier `frontend/.env` (optionnel, la valeur par défaut est `http://localhost:5000`) :

```env
VITE_API_BASE_URL=http://localhost:5173
```

---

## 🏗️ Guide de compilation/build

### Backend

```bash
# Build simple
cd backend/PomodoroTimer.Api
dotnet build

# Build en mode Release
dotnet build -c Release

# Publier pour déploiement
dotnet publish -c Release -o ./publish
```

**Via VS Code** : utiliser la tâche pré-configurée `build` (Ctrl+Shift+B) qui exécute :
```
dotnet build backend/PomodoroTimer.Api/PomodoroTimer.Api.csproj
```

### Frontend

```bash
cd frontend

# Build de production (TypeScript check + Vite build)
npm run build
```

Le build frontend génère les fichiers statiques dans `frontend/dist/`.

---

## ▶️ Guide d'exécution du projet

### Exécution locale (développement)

#### 1. Backend (port 5173)

```bash
cd backend/PomodoroTimer.Api
dotnet run
```

Le backend démarre sur `http://localhost:5173`. Swagger UI est accessible à `http://localhost:5173/swagger`.

**Via VS Code** : utiliser "Run and Debug" (F5) avec le profil `http` défini dans `launchSettings.json`.

#### 2. Frontend (port 5000)

```bash
cd frontend
npm run dev
```

Le frontend Vite démarre sur `http://localhost:5000`.

#### 3. Accès

- **Application** : `http://localhost:5000`
- **Swagger API** : `http://localhost:5173/swagger`

### Exécution en preview (frontend build)

```bash
cd frontend
npm run preview
```

### Déploiement Azure

Trois scripts PowerShell sont fournis dans `infrastructure/deployment/azure-cli/` :

1. `01_deploy-backend-with-azure-cli.ps1` — Déploie l'API sur Azure App Service (Linux, Free F1, .NET 9)
2. `02_deploy-frontend-with-azure-cli.ps1` — Déploie le SPA sur Azure Static Web Apps
3. `03_enable-cors-on-backend-with-azure-cli.ps1` — Configure CORS entre frontend et backend déployés

---

## ✅ Lancement des tests

Le projet de tests unitaires `PomodoroTimer.Api.Tests` est configuré dans la solution avec **16 tests** couvrant la fonctionnalité de suppression de compte.

### Exécuter les tests

```bash
cd backend
dotnet test PomodoroTimer.Api.Tests/PomodoroTimer.Api.Tests.csproj --verbosity normal
```

### Tests existants

| Classe de tests | Nb tests | Couverture |
|----------------|----------|------------|
| `AuthControllerDeleteAccountTests` | 8 | Validation PIN, codes HTTP, extraction JWT, délégation au service |
| `AuthServiceDeleteAccountTests` | 4 | Vérification BCrypt, valeurs d'enum `DeleteAccountResult` |

### Packages de tests installés

| Package | Version | Usage |
|---------|---------|-------|
| `xunit` | 2.9.3 | Framework de tests |
| `Moq` | 4.20.72 | Mocking des interfaces (`IAuthService`) |
| `FluentAssertions` | 8.8.0 | Assertions lisibles |
| `coverlet.collector` | 6.0.4 | Collecte de couverture de code |
| `Microsoft.NET.Test.Sdk` | 17.14.0 | SDK de tests .NET |

---

## 📦 Structure du projet

```
ghc-workshop/
├── backend/                                 # API .NET 9
│   ├── PomodoroTimer.sln                    # Solution Visual Studio
│   └── PomodoroTimer.Api/
│       ├── PomodoroTimer.Api.csproj         # Fichier projet (.NET 9, NuGet packages)
│       ├── Program.cs                       # Point d'entrée — DI, auth JWT, CORS, Swagger
│       ├── appsettings.json                 # Config : ConnectionString, JwtSecret, AllowedOrigins
│       ├── appsettings.Development.json     # Override de log level pour le dev
│       ├── Properties/
│       │   └── launchSettings.json          # Profils de lancement (port 5173)
│       ├── Controllers/
│       │   ├── AuthController.cs            # POST register/login, DELETE account (JWT requis)
│       │   ├── SessionsController.cs        # GET/POST sessions (JWT requis)
│       │   ├── SettingsController.cs        # GET/POST settings (JWT requis)
│       │   └── StatsController.cs           # ⚠️ Stubs — GET summary/ranking non implémentés
│       ├── Models/
│       │   ├── User.cs                      # Id (Guid), Username, PinHash, CreatedAt
│       │   ├── UserSettings.cs              # Préférences utilisateur (durées, thèmes, sons)
│       │   └── PomodoroSession.cs           # Session : type, durée, complétée, date
│       ├── Interfaces/
│       │   ├── IAuthService.cs              # RegisterAsync, LoginAsync, GenerateJwtToken, DeleteAccountAsync
│       │   ├── ISessionService.cs           # RecordSessionAsync, GetSessionsAsync
│       │   └── ISettingsService.cs          # GetSettingsAsync, SaveSettingsAsync
│       ├── Services/
│       │   ├── AuthService.cs               # BCrypt + JWT, PIN 6 chiffres, transaction user+settings
│       │   ├── SessionService.cs            # CRUD sessions via Dapper
│       │   └── SettingsService.cs           # CRUD settings via Dapper
│       ├── Data/
│       │   └── PomodoroDbContext.cs          # IDbConnectionFactory + SqlConnectionFactory (PAS EF Core)
│       ├── BusinessObjects/                 # DTOs pour stats (non utilisés actuellement)
│       │   ├── AllTimeStats.cs
│       │   ├── CalendarDay.cs
│       │   ├── DailyBreakdown.cs
│       │   ├── DailyStats.cs
│       │   ├── MonthlyStats.cs
│       │   ├── Pagination.cs
│       │   ├── RankingEntry.cs
│       │   └── WeeklyStats.cs
│       ├── Requests/                        # DTOs des requêtes API
│       │   ├── DeleteAccountRequest.cs
│       │   ├── LoginRequest.cs
│       │   ├── RegisterRequest.cs
│       │   ├── SessionRequest.cs
│       │   └── SettingsRequest.cs
│       └── Responses/                       # DTOs des réponses API
│           ├── AuthResponse.cs
│           ├── RankingResponse.cs
│           ├── SessionResponse.cs
│           └── SettingsResponse.cs
│   └── PomodoroTimer.Api.Tests/             # Tests unitaires (xUnit)
│       ├── PomodoroTimer.Api.Tests.csproj
│       └── Controllers/
│           ├── AuthControllerDeleteAccountTests.cs
│           └── Services/
│               └── AuthServiceDeleteAccountTests.cs
├── frontend/                                # SPA Vue 3 + TypeScript
│   ├── package.json                         # Dépendances npm, scripts (dev/build/preview)
│   ├── vite.config.ts                       # Vite : plugin Vue, alias @, port 5000
│   ├── tailwind.config.js                   # Tailwind CSS 4
│   ├── tsconfig.json                        # Config TypeScript racine
│   ├── index.html                           # Point d'entrée HTML
│   └── src/
│       ├── main.ts                          # Bootstrap Vue 3 + Pinia + Router
│       ├── App.vue                          # Layout principal (navbar + RouterView)
│       ├── style.css                        # Styles globaux Tailwind
│       ├── router/
│       │   └── index.ts                     # Routes : / (Timer), /settings, /profile (guest)
│       ├── views/
│       │   ├── HomeView.vue                 # Vue minuteur principal
│       │   ├── ProfileView.vue              # Inscription / Connexion / Mode invité
│       │   └── SettingsView.vue             # Paramètres utilisateur + zone danger (suppression compte)
│       ├── components/
│       │   ├── DeleteAccountModal.vue       # Modale de confirmation suppression de compte
│       │   └── ui/                          # Composants UI réutilisables (Button, Card, Input)
│       ├── stores/
│       │   ├── auth.ts                      # Store Pinia : état auth, localStorage, deleteAccount
│       │   ├── settings.ts                  # Store Pinia : paramètres, watch auto-save
│       │   └── timer.ts                     # Store Pinia : logique minuteur, modes, notifications
│       ├── api/
│       │   ├── client.ts                    # Axios instance + intercepteurs JWT/401
│       │   ├── auth.ts                      # API auth (register, login, deleteAccount)
│       │   ├── sessions.ts                  # API sessions (create, history)
│       │   └── settings.ts                  # API settings (get, save)
│       ├── types/
│       │   └── index.ts                     # Types TS : SessionType, UserSettings, User, PomodoroSession
│       └── lib/
│           └── utils.ts                     # Utilitaires (cn pour class merging)
├── sql/tables/                              # Scripts DDL pour la base de données
│   ├── 01_users.sql                         # Table users (UNIQUEIDENTIFIER PK)
│   ├── 02_user_settings.sql                 # Table user_settings (FK users, CASCADE)
│   └── 03_pomodoro_sessions.sql             # Table pomodoro_sessions (FK users, CASCADE, CHECK constraints)
├── docs/
│   ├── constitution.md                      # Principes du projet (qualité, tests, UX, performance)
│   └── product-requirements.md              # Exigences produit détaillées
├── .spec-kit/specs/                         # Spécifications de fonctionnalités
│   ├── _template.spec.md                    # Template de spec (7 sections en français)
│   └── account-deletion.spec.md             # Spec suppression de compte
└── infrastructure/deployment/
    ├── azure-cli/
    │   ├── 01_deploy-backend-with-azure-cli.ps1
    │   ├── 02_deploy-frontend-with-azure-cli.ps1
    │   └── 03_enable-cors-on-backend-with-azure-cli.ps1
    └── local/
        └── deploy-locally-with-vs-code.md   # Guide de développement local
```

### Schéma de base de données

```
┌───────────────────┐       ┌────────────────────────┐       ┌──────────────────────────┐
│      users        │       │    user_settings        │       │   pomodoro_sessions      │
├───────────────────┤       ├────────────────────────┤       ├──────────────────────────┤
│ id (PK, GUID)     │──1:1─►│ user_id (PK, FK)       │       │ id (PK, INT IDENTITY)    │
│ username (UNIQUE)  │       │ public_username         │       │ user_id (FK)             │
│ pin_hash           │       │ pomodoro_duration (25)  │       │ session_type             │
│ created_at         │       │ short_break_duration (5)│       │ duration_seconds         │
└───────────────────┘       │ long_break_duration (15)│       │ is_completed             │
         │                  │ notifications_enabled   │       │ completed_at             │
         │                  │ notification_sound      │       └──────────────────────────┘
         │                  │ notification_volume     │                    ▲
         │                  │ theme_focus (#BA4949)   │                    │
         │                  │ theme_short_break       │                    │
         │                  │ theme_long_break        │                    │
         │                  │ auto_start_breaks       │                    │
         │                  │ auto_start_pomodoro     │                    │
         │                  │ long_break_interval (4) │                    │
         │                  │ updated_at              │                    │
         │                  └────────────────────────┘                    │
         └──────────────────────────1:N──────────────────────────────────┘
```

### Conventions de nommage

| Couche | Convention | Exemple |
|--------|-----------|---------|
| C# Classes/Méthodes | PascalCase | `AuthService`, `RegisterAsync` |
| C# Interfaces | Préfixe `I` + PascalCase | `IAuthService` |
| SQL Tables/Colonnes | snake_case | `user_settings`, `pomodoro_duration` |
| TypeScript Types | PascalCase | `UserSettings`, `SessionType` |
| Vue Components | PascalCase (fichiers), kebab-case (templates) | `HomeView.vue` |
| API Routes | kebab-case lowercase | `/api/auth/register` |
| Fichiers de configuration | camelCase (JSON keys) | `pomodoroDuration` |

---

## 🤝 Contribution et bonnes pratiques

### Patterns architecturaux

- **Backend** : Architecture en couches Controller → Interface → Service → Dapper (SQL brut)
- **Frontend** : Composition API (Vue 3 `<script setup>`), stores Pinia pour la gestion d'état
- **Accès données** : Dapper avec SQL brut (pas d'Entity Framework) — toutes les requêtes sont dans les classes de services
- **Injection de dépendances** : services enregistrés comme `Scoped` dans `Program.cs`

### Règles pour les agents IA

1. **Pas d'Entity Framework** : ce projet utilise Dapper. Toute interaction avec la base passe par `IDbConnectionFactory` et des requêtes SQL brutes
2. **JWT uniquement** : l'authentification utilise des tokens JWT Bearer (HMAC-SHA256). Le `userId` est extrait des claims JWT (`ClaimTypes.NameIdentifier`)
3. **PIN à 6 chiffres** : les mots de passe sont des PINs numériques de 6 chiffres, hashés avec BCrypt
4. **Ports** : backend sur `5173`, frontend sur `5000` — ne pas inverser
5. **CORS** : configuré via `AllowedOrigins` dans `appsettings.json`
6. **Nullable activé** : le projet C# a `<Nullable>enable</Nullable>` — traiter correctement les types nullables
7. **Swagger** : toujours activé, accessible à `/swagger` — utile pour tester les endpoints
8. **Sessions types** : uniquement `pomodoro`, `short_break`, `long_break` — validé côté service
9. **StatsController** : endpoints stubs à implémenter — les business objects existent déjà dans `BusinessObjects/`
10. **Tests unitaires** : le projet `PomodoroTimer.Api.Tests` (xUnit + Moq + FluentAssertions) contient 16 tests — ajouter des tests pour toute nouvelle fonctionnalité

### Ajouter un nouvel endpoint

1. Créer le DTO Request dans `Requests/`
2. Créer le DTO Response dans `Responses/`
3. Définir la méthode dans l'interface appropriée (`Interfaces/`)
4. Implémenter dans le service correspondant (`Services/`) avec Dapper
5. Ajouter l'action dans le contrôleur (`Controllers/`) avec `[Authorize]` si authentification requise
6. Enregistrer le service dans `Program.cs` si nouveau service (DI `AddScoped`)

### Ajouter un nouveau store frontend

1. Créer le store dans `frontend/src/stores/`
2. Utiliser `defineStore` de Pinia avec Composition API (`setup` function)
3. Créer les fonctions API dans `frontend/src/api/`
4. Définir les types dans `frontend/src/types/index.ts`

### Variables d'environnement

| Variable | Emplacement | Description |
|----------|-------------|-------------|
| `ConnectionStrings:DatabaseConnectionString` | `appsettings.json` | Chaîne de connexion SQL Server |
| `JwtSecret` | `appsettings.json` | Clé secrète JWT (min 32 caractères) |
| `AllowedOrigins` | `appsettings.json` | Origines CORS autorisées (tableau JSON) |
| `EnableSwagger` | `appsettings.json` | Active/désactive Swagger (actuellement toujours activé) |
| `VITE_API_BASE_URL` | `frontend/.env` | URL de l'API backend (défaut: `http://localhost:5000`) |

---

## 📄 Licence

Projet interne — aucune licence open-source définie.
