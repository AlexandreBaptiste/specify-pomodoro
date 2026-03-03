# 📋 Product Requirements Document — Pomodoro Timer

## 💡 Objectif du projet

Créer une application web complète de gestion du temps basée sur la technique Pomodoro, permettant aux utilisateurs d'améliorer leur productivité grâce à des sessions de travail chronométrées, des pauses structurées, et un suivi personnalisé de leurs habitudes de travail.

### Problématique adressée

Les utilisateurs ont besoin d'un outil simple mais efficace pour :
- Structurer leur temps de travail en sessions focus de 25 minutes
- S'assurer de prendre des pauses régulières pour maintenir la concentration
- Suivre leurs progrès au fil du temps
- Personnaliser l'expérience selon leurs préférences (durées, thèmes, sons)
- Accéder à leurs statistiques depuis n'importe quel appareil

### Vision du produit

Une application Pomodoro moderne, accessible, qui combine :
- **Simplicité d'utilisation** : interface épurée, démarrage immédiat sans friction
- **Personnalisation** : contrôle total sur les durées, thèmes visuels et sons
- **Persistance** : sauvegarde cloud des sessions et paramètres
- **Accessibilité** : fonctionne sur tous les appareils (responsive)
- **Mode invité** : utilisation immédiate sans inscription obligatoire

---

## 🎯 Fonctionnalités principales

### 1. Minuteur Pomodoro ⏱️

| Fonctionnalité | Description | Statut |
|---------------|-------------|--------|
| **Trois modes** | Focus (25 min), Pause courte (5 min), Pause longue (15 min) | ✅ Implémenté |
| **Contrôles minuteur** | Play, Pause, Skip, Reset | ✅ Implémenté |
| **Progression visuelle** | Barre de progression, temps restant affiché en grand format | ✅ Implémenté |
| **Compteur quotidien** | Nombre de sessions complétées aujourd'hui | ✅ Implémenté |
| **Changement de mode** | Sélecteur de mode avec couleur thématique dynamique | ✅ Implémenté |
| **Auto-progression** | Passage automatique au mode suivant (pause courte/longue selon l'intervalle) | ✅ Implémenté |
| **Auto-démarrage** | Démarrage automatique des pauses et des pomodoros (configurable) | ✅ Implémenté |
| **Notifications** | Notification navigateur + son à la fin d'une session | ✅ Implémenté |
| **Mise à jour du titre** | Temps restant affiché dans l'onglet du navigateur | ✅ Implémenté |

**Règle métier** : Le long break intervient tous les N pomodoros (configurable, défaut : 4).

---

### 2. Authentification 🔐

| Fonctionnalité | Description | Statut |
|---------------|-------------|--------|
| **Inscription** | Création de compte avec username (3-50 caractères) + PIN (6 chiffres numériques) | ✅ Implémenté |
| **Connexion** | Authentification par username + PIN, retourne JWT token (30 jours) | ✅ Implémenté |
| **Mode invité** | Utilisation sans compte, données en localStorage uniquement | ✅ Implémenté |
| **Déconnexion** | Clear du token JWT et redirection vers profile | ✅ Implémenté |
| **Persistance** | Token stocké en localStorage, auto-login au rechargement | ✅ Implémenté |
| **Protection** | Redirection automatique sur 401 (token expiré/invalide) | ✅ Implémenté |
| **Sécurité PIN** | Hachage BCrypt, validation format (6 chiffres) | ✅ Implémenté |

**Règle métier** : Les PINs sont hachés avec BCrypt avant stockage. Le JWT contient `userId` (GUID) et `username` dans les claims.

---

### 3. Gestion des sessions 📝

| Fonctionnalité | Description | Statut |
|---------------|-------------|--------|
| **Enregistrement** | Sauvegarde automatique des sessions complétées (type, durée, date) | ✅ Implémenté |
| **Types de sessions** | `pomodoro`, `short_break`, `long_break` | ✅ Implémenté |
| **Historique** | Récupération des sessions passées avec filtres date et limit | ✅ Implémenté |
| **Persistance cloud** | Enregistrement en base de données pour utilisateurs authentifiés | ✅ Implémenté |
| **Persistance locale** | Stockage en localStorage pour mode invité | ✅ Implémenté |

**Règles métier** :
- Seules les sessions marquées `isCompleted = true` sont enregistrées
- La durée doit être strictement positive (validée côté service)
- Les sessions sont liées à l'utilisateur via FK `user_id` (CASCADE delete)

---

### 4. Paramètres utilisateur ⚙️

| Fonctionnalité | Description | Statut |
|---------------|-------------|--------|
| **Profil** | Nom public d'affichage (optionnel) | ✅ Implémenté |
| **Durées personnalisées** | Pomodoro (défaut 25 min), Pause courte (5 min), Pause longue (15 min) | ✅ Implémenté |
| **Notifications** | Toggle on/off, sélection du son (6 choix : bell_1 à bell_6) | ✅ Implémenté |
| **Volume** | Curseur de 0 à 100% (défaut : 80%) | ✅ Implémenté |
| **Thèmes visuels** | Color pickers pour Focus, Pause courte, Pause longue | ✅ Implémenté |
| **Auto-start** | Toggle auto-démarrage des pauses / pomodoros | ✅ Implémenté |
| **Intervalle long break** | Nombre de pomodoros avant une pause longue (défaut : 4) | ✅ Implémenté |
| **Réinitialisation** | Bouton "Reset to defaults" | ✅ Implémenté |
| **Sauvegarde** | Auto-save en localStorage + sync API si authentifié | ✅ Implémenté |

**Valeurs par défaut** :
```json
{
  "pomodoroDuration": 25,
  "shortBreakDuration": 5,
  "longBreakDuration": 15,
  "notificationsEnabled": true,
  "notificationSound": "bell_1",
  "notificationVolume": 80,
  "themeFocus": "#BA4949",
  "themeShortBreak": "#38858A",
  "themeLongBreak": "#397097",
  "autoStartBreaks": false,
  "autoStartPomodoro": false,
  "longBreakInterval": 4
}
```

---

### 5. Statistiques et classement 📊

| Fonctionnalité | Description | Statut |
|---------------|-------------|--------|
| **Statistiques personnelles** | Temps total de focus, nombre de pomodoros, streak, âge du compte | ⚠️ **Non implémenté** (stub) |
| **Statistiques quotidiennes** | Focus time et pomodoros complétés pour aujourd'hui | ⚠️ **Non implémenté** (stub) |
| **Statistiques hebdomadaires** | Breakdown journalier de la semaine | ⚠️ **Non implémenté** (stub) |
| **Statistiques mensuelles** | Calendrier du mois avec focus time par jour | ⚠️ **Non implémenté** (stub) |
| **All-time stats** | Total lifetime, streak actuel/max, âge compte | ⚠️ **Non implémenté** (stub) |
| **Classement global** | Top utilisateurs par temps de focus total, pagination | ⚠️ **Non implémenté** (stub) |

**État actuel** : Les business objects sont définis (`AllTimeStats`, `DailyStats`, `WeeklyStats`, `MonthlyStats`, `RankingEntry`, `Pagination`) mais les endpoints `api/stats/summary` et `api/stats/ranking` retournent des réponses vides.

**Roadmap** : Implémentation des calculs SQL dans `StatsController` et création d'un `IStatsService`.

---

### 6. Interface utilisateur 🎨

| Fonctionnalité | Description | Statut |
|---------------|-------------|--------|
| **Responsive design** | Adaptatif mobile/tablette/desktop | ✅ Implémenté (Tailwind) |
| **Thèmes dynamiques** | Couleur d'accentuation change selon le mode actuel | ✅ Implémenté |
| **Navigation** | Barre de navigation fixe : Timer, Settings, Profile/Logout | ✅ Implémenté |
| **Composants UI** | Bibliothèque Radix Vue (Button, Card, Input) | ✅ Implémenté |
| **Icons** | Lucide Vue Next (play, pause, skip, settings, etc.) | ✅ Implémenté |
| **Animations** | Transitions fluides (Tailwind transitions) | ✅ Implémenté |

---

## 👤 Type d'utilisateurs

### 1. Utilisateur invité (Guest User)

**Caractéristiques** :
- Aucune inscription requise
- Données stockées uniquement en **localStorage** (navigateur local)
- Nom d'affichage : "Anonymous \<nombre aléatoire\>"
- Accès à toutes les fonctionnalités du minuteur et paramètres
- **Limitations** :
  - Pas d'historique de sessions persistant (perte au vidage du cache)
  - Pas d'accès au classement global
  - Pas de synchronisation multi-appareils
  - Pas d'accès aux statistiques avancées

**Parcours utilisateur** :
1. Visite `http://localhost:5000`
2. Clique sur "Continue as guest"
3. Utilise le minuteur immédiatement
4. Peut personnaliser les paramètres (sauvés en localStorage)

---

### 2. Utilisateur authentifié (Authenticated User)

**Caractéristiques** :
- Compte avec username unique + PIN 6 chiffres
- Token JWT (durée : 30 jours)
- Données sauvegardées en **base de données Azure SQL**
- Nom d'affichage personnalisable (`publicUsername`)
- Accès complet à toutes les fonctionnalités

**Avantages** :
- ✅ Historique de sessions persistant et récupérable
- ✅ Synchronisation des paramètres entre appareils
- ✅ Accès aux statistiques détaillées (quand implémenté)
- ✅ Participation au classement global (quand implémenté)
- ✅ Pas de perte de données au changement de navigateur

**Parcours utilisateur** :
1. Visite `/profile`
2. Choisit "Create new profile"
3. Saisit username (3-50 caractères) et PIN (6 chiffres)
4. Reçoit JWT token automatiquement
5. Est redirigé vers `/` (Timer)
6. Le token est persisté en localStorage (auto-login lors des prochaines visites)

---

### 3. Utilisateur récurrent (Returning User)

**Caractéristiques** :
- Utilisateur authentifié qui revient sur l'application
- Token JWT toujours valide (< 30 jours)
- Accès direct au timer sans reconnexion

**Parcours utilisateur** :
1. Visite `http://localhost:5000`
2. L'application détecte le token JWT valide en localStorage
3. Auto-login automatique
4. Redirection directe vers `/` (Timer)
5. Récupération des paramètres depuis l'API

---

### 4. Utilisateur migrant (Guest → Authenticated)

**Scénario** : Un utilisateur invité décide de créer un compte pour sauvegarder ses données.

**Parcours utilisateur** :
1. Utilise l'app en mode invité
2. Clique sur "Profile" dans la navbar
3. Crée un compte (register)
4. **⚠️ Limitation actuelle** : Les sessions en localStorage ne sont pas automatiquement migrées vers la BDD

**Amélioration future** : Implémenter une migration automatique des sessions localStorage vers l'API lors de la première connexion après création de compte.

---

## 📊 Spécifications techniques

### Architecture générale

```
┌─────────────────────────────────────────────────────────────────┐
│                         Frontend (Vue 3 SPA)                     │
│  ┌────────────┐  ┌────────────┐  ┌────────────┐  ┌────────────┐│
│  │  Timer     │  │  Profile   │  │  Settings  │  │  Stats     ││
│  │  (Home)    │  │  Auth      │  │  Config    │  │  (Future)  ││
│  └────────────┘  └────────────┘  └────────────┘  └────────────┘│
│         │                │                │                │     │
│         └────────────────┴────────────────┴────────────────┘     │
│                              │                                   │
│                     ┌────────▼────────┐                          │
│                     │   Pinia Stores  │                          │
│                     │  auth, settings,│                          │
│                     │      timer      │                          │
│                     └────────┬────────┘                          │
│                              │                                   │
│                     ┌────────▼────────┐                          │
│                     │  Axios Client   │                          │
│                     │  JWT Interceptor│                          │
│                     └────────┬────────┘                          │
└──────────────────────────────┼────────────────────────────────────┘
                               │ HTTP REST
                               │ (JSON)
┌──────────────────────────────▼────────────────────────────────────┐
│                    Backend (ASP.NET Core 9 API)                   │
│  ┌─────────────┐  ┌─────────────┐  ┌─────────────┐  ┌──────────┐│
│  │AuthController│ │SessionsCtrl │ │SettingsCtrl │ │StatsCtrl ││
│  │   (public)   │ │  [Authorize]│ │  [Authorize]│ │[Authorize]││
│  └──────┬───────┘  └──────┬──────┘  └──────┬──────┘  └─────┬────┘│
│         │                 │                 │               │     │
│  ┌──────▼──────────────────▼─────────────────▼───────────────▼───┐│
│  │                     Service Layer                             ││
│  │  AuthService  │  SessionService  │  SettingsService  │ (Stats)││
│  │  - BCrypt     │  - CRUD sessions │  - CRUD settings  │        ││
│  │  - JWT Gen    │  - Validation    │  - Defaults       │        ││
│  └──────┬──────────────────┬─────────────────┬──────────────────┘│
│         │                  │                  │                    │
│  ┌──────▼──────────────────▼──────────────────▼──────────────────┐│
│  │              Data Access (Dapper + SQL brut)                  ││
│  │                  IDbConnectionFactory                         ││
│  │                  SqlConnectionFactory                         ││
│  └──────────────────────────────┬──────────────────────────────┘│
└─────────────────────────────────┼─────────────────────────────────┘
                                  │ ADO.NET
                                  │ SqlConnection
┌─────────────────────────────────▼─────────────────────────────────┐
│                      Azure SQL Database                           │
│  ┌───────────────┐  ┌──────────────────┐  ┌───────────────────┐  │
│  │    users      │  │  user_settings   │  │ pomodoro_sessions │  │
│  │   (GUID PK)   │──┤   (FK, 1:1)      │  │   (FK, 1:N)       │  │
│  │   username    │  │   preferences    │  │   type, duration  │  │
│  │   pin_hash    │  │   themes, sounds │  │   completed_at    │  │
│  └───────────────┘  └──────────────────┘  └───────────────────┘  │
└───────────────────────────────────────────────────────────────────┘
```

---

### Stack technique détaillée

| Couche | Technologie | Version | Justification |
|--------|-------------|---------|---------------|
| **Frontend Framework** | Vue 3 (Composition API) | 3.5.24 | Réactivité moderne, `<script setup>` concis |
| **Build Tool** | Vite | 7.2.2 | Build ultra-rapide, HMR instantané |
| **Language** | TypeScript | 5.9.3 | Type-safety, meilleure DX |
| **Routing** | Vue Router | 4.6.3 | SPA routing avec guards |
| **State Management** | Pinia | 3.0.4 | Store Vuex moderne, composition API native |
| **HTTP Client** | Axios | 1.13.2 | Interceptors pour JWT, gestion erreurs |
| **UI Framework** | Tailwind CSS | 4.1.17 | Utility-first, responsive facile |
| **UI Components** | Radix Vue | 1.9.17 | Accessible, headless components |
| **Icons** | Lucide Vue Next | 0.553.0 | Icons modernes, tree-shakeable |
| **Backend Framework** | ASP.NET Core | 9.0 | Performance, DI native, minimal API |
| **ORM** | Dapper | 2.1.66 | Micro-ORM, contrôle SQL total |
| **Database Driver** | Microsoft.Data.SqlClient | 6.1.3 | Connecteur SQL Server officiel |
| **Authentication** | JWT Bearer | 9.0.11 | Stateless, scalable |
| **Password Hashing** | BCrypt.Net-Next | 4.0.3 | Algorithme résistant aux rainbow tables |
| **API Documentation** | Swagger/OpenAPI | 9.0.6 | Auto-génération docs, testabilité |
| **Database** | Azure SQL | — | Cloud-native, managed service |
| **Hosting Backend** | Azure App Service | Linux Free F1 | Déploiement facile, .NET 9 support |
| **Hosting Frontend** | Azure Static Web Apps | Free SKU | CDN global, CI/CD intégré |

---

### Configuration réseau

| Service | Port | URL |
|---------|------|-----|
| Frontend Dev | 5000 | `http://localhost:5000` |
| Backend Dev | 5173 | `http://localhost:5173` |
| Swagger UI | 5173 | `http://localhost:5173/swagger` |
| Production Frontend | 443 | `https://<app>.azurestaticapps.net` |
| Production Backend | 443 | `https://<app>.azurewebsites.net` |

---

### Schéma de base de données (DDL)

#### Table `users`

```sql
CREATE TABLE users (
    id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    username NVARCHAR(50) NOT NULL UNIQUE,
    pin_hash NVARCHAR(255) NOT NULL,
    created_at DATETIME2 DEFAULT GETDATE()
);
CREATE INDEX idx_users_username ON users(username);
```

#### Table `user_settings`

```sql
CREATE TABLE user_settings (
    user_id UNIQUEIDENTIFIER PRIMARY KEY,
    public_username NVARCHAR(50),
    pomodoro_duration INT DEFAULT 25,
    short_break_duration INT DEFAULT 5,
    long_break_duration INT DEFAULT 15,
    notifications_enabled BIT DEFAULT 1,
    notification_sound NVARCHAR(50) DEFAULT 'bell_1',
    notification_volume INT DEFAULT 80,
    theme_focus NVARCHAR(10) DEFAULT '#BA4949',
    theme_short_break NVARCHAR(10) DEFAULT '#38858A',
    theme_long_break NVARCHAR(10) DEFAULT '#397097',
    auto_start_breaks BIT DEFAULT 0,
    auto_start_pomodoro BIT DEFAULT 0,
    long_break_interval INT DEFAULT 4,
    updated_at DATETIME2 DEFAULT GETDATE(),
    FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE CASCADE
);
```

#### Table `pomodoro_sessions`

```sql
CREATE TABLE pomodoro_sessions (
    id INT IDENTITY(1,1) PRIMARY KEY,
    user_id UNIQUEIDENTIFIER NOT NULL,
    session_type NVARCHAR(20) NOT NULL CHECK (session_type IN ('pomodoro', 'short_break', 'long_break')),
    duration_seconds INT NOT NULL CHECK (duration_seconds >= 0),
    is_completed BIT DEFAULT 1,
    completed_at DATETIME2 DEFAULT GETDATE(),
    FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE CASCADE
);
CREATE INDEX idx_sessions_user_date ON pomodoro_sessions(user_id, completed_at);
CREATE INDEX idx_sessions_user_duration ON pomodoro_sessions(user_id, duration_seconds);
```

---

### Endpoints API (REST)

| Méthode | Route | Auth | Body | Response | Description |
|---------|-------|------|------|----------|-------------|
| `POST` | `/api/auth/register` | Non | `{ username, pin }` | `{ userId, username, bearerToken }` | Inscription, retourne JWT |
| `POST` | `/api/auth/login` | Non | `{ username, pin }` | `{ userId, username, bearerToken }` | Authentification |
| `POST` | `/api/sessions` | JWT | `{ type, durationSeconds, isCompleted, completedAt }` | `{ id }` | Enregistrer session |
| `GET` | `/api/sessions?startDate=&endDate=&limit=` | JWT | — | `[{ type, durationSeconds, isCompleted, completedAt }]` | Historique sessions |
| `GET` | `/api/settings` | JWT | — | `{ pomodoroDuration, ..., updatedAt }` | Récupérer paramètres |
| `POST` | `/api/settings` | JWT | `{ pomodoroDuration, ..., longBreakInterval }` | `200 OK` | Sauvegarder paramètres |
| `GET` | `/api/stats/summary` | JWT | — | `{}` | ⚠️ Stub (non implémenté) |
| `GET` | `/api/stats/ranking?page=1&limit=50` | JWT | — | `{}` | ⚠️ Stub (non implémenté) |

**Codes d'erreur** :
- `400 Bad Request` : Validation échouée (username existe, PIN invalide, etc.)
- `401 Unauthorized` : Token JWT manquant ou invalide
- `404 Not Found` : Ressource inexistante (settings non trouvés)
- `500 Internal Server Error` : Erreur base de données ou exception non gérée

---

### Sécurité

| Aspect | Implémentation | Détails |
|--------|----------------|---------|
| **Authentification** | JWT Bearer (HMAC-SHA256) | Token expirant après 30 jours |
| **Hachage PINs** | BCrypt (work factor par défaut) | Stocké dans colonne `pin_hash` |
| **Validation PINs** | Regex `^\d{6}$` | Exactement 6 chiffres numériques |
| **Validation usernames** | 3-50 caractères, unique | Index unique sur `users.username` |
| **CORS** | Whitelist via `AllowedOrigins` | Configured in `appsettings.json` |
| **SQL Injection** | Paramètres Dapper | Toutes les queries utilisent des paramètres nommés |
| **HTTPS** | Obligatoire en production | Azure App Service + Static Web Apps |
| **Secrets** | Variables d'environnement | JWT secret, connection string |

**Faiblesses connues** :
- ⚠️ Pas de rate limiting sur `/api/auth/login` (risque brute-force)
- ⚠️ Pas de verrouillage de compte après N tentatives échouées
- ⚠️ Pas de 2FA ou MFA
- ⚠️ Pas de rotation automatique des secrets JWT

---

### Persistence et stockage

| Type de données | Utilisateur invité | Utilisateur authentifié |
|----------------|-------------------|------------------------|
| **Sessions Pomodoro** | localStorage uniquement | Azure SQL (table `pomodoro_sessions`) |
| **Paramètres** | localStorage uniquement | Azure SQL (table `user_settings`) + sync localStorage |
| **Token JWT** | N/A | localStorage (`auth` key) |
| **Username** | N/A | localStorage + JWT claims |
| **Nom d'affichage** | "Anonymous N" (généré) | `public_username` ou username |

**localStorage keys** :
- `auth` : `{ user: { id, username, bearerToken, createdAt }, isAuthenticated, error, isLoading }`
- `settings` : `{ pomodoroDuration, shortBreakDuration, ..., longBreakInterval }`
- `timer` : (non persisté actuellement — état volatile)

---

### Performance et scalabilité

| Aspect | Stratégie | Détails |
|--------|-----------|---------|
| **Caching** | Aucun actuellement | Opportunité : cacher settings en mémoire avec invalidation |
| **Indexation BDD** | ✅ Indexes sur FK + colonnes de filtre | `users.username`, `sessions(user_id, completed_at)` |
| **Requêtes N+1** | Non applicable (Dapper SQL brut) | Contrôle total sur les queries |
| **Pagination** | ✅ Limite configurable sur `/api/sessions` | Paramètre `limit` (défaut non spécifié) |
| **CDN** | ✅ Azure Static Web Apps (CDN global) | Distribution automatique des assets frontend |
| **Compression** | ✅ ASP.NET Core compression | Activée par défaut |
| **Tree-shaking** | ✅ Vite build | Elimination du code mort |

---

### Déploiement et CI/CD

| Environnement | Service Azure | Déploiement | Scaling |
|---------------|---------------|-------------|---------|
| **Frontend** | Azure Static Web Apps (Free) | PowerShell script `02_deploy-frontend-with-azure-cli.ps1` | CDN global automatique |
| **Backend** | Azure App Service (Linux Free F1) | PowerShell script `01_deploy-backend-with-azure-cli.ps1` | Vertical scaling manuel |
| **Database** | Azure SQL Database | Scripts DDL manuels | Managed service, DTU-based |

**Process de déploiement** :
1. Build backend : `dotnet publish -c Release`
2. Zip du dossier publish
3. `az webapp deploy --src-path <zip>`
4. Build frontend : `npm run build`
5. Déploiement Static Web App via `@azure/static-web-apps-cli`
6. Configuration CORS : `AllowedOrigins__0` app setting

---

### Monitoring et observabilité

| Aspect | Statut | Amélioration future |
|--------|--------|---------------------|
| **Logs applicatifs** | ⚠️ Logs par défaut ASP.NET Core (console) | Azure Application Insights |
| **Metrics** | ❌ Aucune métrique custom | Metrics sur durées de sessions, taux d'achèvement |
| **Error tracking** | ❌ Pas de tracking centralisé | Sentry ou Application Insights |
| **Health checks** | ❌ Pas de endpoint `/health` | Ajouter endpoint pour monitoring Azure |
| **Alerting** | ❌ Aucune alerte configurée | Alertes sur erreurs 5xx, temps de réponse |

---

### Variables d'environnement

#### Backend (`appsettings.json`)

| Variable | Type | Exemple | Obligatoire |
|----------|------|---------|-------------|
| `ConnectionStrings:DatabaseConnectionString` | string | `Server=...;Initial Catalog=pomodoro_db;User ID=...;Password=...` | ✅ Oui |
| `JwtSecret` | string | `your-super-secret-jwt-key-minimum-32-characters-long` | ✅ Oui |
| `AllowedOrigins` | string[] | `["http://localhost:5000", "https://*.azurestaticapps.net"]` | ✅ Oui |
| `EnableSwagger` | bool | `true` | ❌ Non (actuellement toujours activé) |

#### Frontend (`.env`)

| Variable | Type | Exemple | Obligatoire |
|----------|------|---------|-------------|
| `VITE_API_BASE_URL` | string | `http://localhost:5173` ou `https://<app>.azurewebsites.net` | ❌ Non (défaut: `http://localhost:5000`) |

---

### Tests (roadmap)

| Type de test | Frameworks | Couverture cible | Statut |
|-------------|-----------|------------------|--------|
| **Tests unitaires backend** | xUnit + Moq + FluentAssertions | Services (Auth, Session, Settings) | ❌ À créer |
| **Tests d'intégration backend** | Microsoft.AspNetCore.Mvc.Testing + TestContainers | Endpoints API | ❌ À créer |
| **Tests unitaires frontend** | Vitest + Vue Test Utils | Stores Pinia, composables | ❌ À créer |
| **Tests E2E** | Playwright ou Cypress | Parcours utilisateur critiques (auth, timer) | ❌ À créer |
| **Tests de charge** | k6 ou Artillery | Performance endpoints API (> 100 req/s) | ❌ À créer |

---

### Contraintes et limitations actuelles

| Limitation | Impact | Workaround/Roadmap |
|-----------|--------|---------------------|
| ⚠️ **Stats non implémentées** | Pas de statistiques ni classement | Implémenter `StatsController` avec requêtes SQL d'agrégation |
| ⚠️ **Pas de migration invité → authentifié** | Perte des sessions localStorage lors de l'inscription | Endpoint POST `/api/sessions/bulk` pour migration |
| ⚠️ **Pas de tests automatisés** | Risque de régression | Créer projet xUnit + Vitest |
| ⚠️ **Pas de rate limiting** | Vulnérable au brute-force sur `/auth/login` | Middleware ASP.NET Core Rate Limiting (built-in depuis .NET 7) |
| ⚠️ **JWT non révocable** | Token valide même après logout côté client | Implémenter blacklist Redis ou refresh tokens |
| ⚠️ **Pas de soft delete** | Suppression cascade définitive | Ajouter colonnes `is_deleted` + `deleted_at` |
| ⚠️ **Frontend monolithique** | Tout le code chargé d'un coup | Code splitting par route (lazy loading) |
| ⚠️ **Pas de PWA** | Pas d'offline mode ni d'installation | Service Worker + manifest.json |

---

### Roadmap fonctionnelle

| Phase | Fonctionnalités | Priorité |
|-------|----------------|----------|
| **Phase 1** (Actuelle) | Timer, Auth, Sessions, Settings | ✅ Complète |
| **Phase 2** | Statistiques personnelles (daily/weekly/monthly) | 🔴 Haute |
| **Phase 3** | Classement global avec pagination | 🟠 Moyenne |
| **Phase 4** | Objectifs personnels et streaks visuels | 🟡 Faible |
| **Phase 5** | Partage de profil public, réseaux sociaux | 🟢 Future |
| **Phase 6** | Intégration calendrier (Google Calendar, Outlook) | 🟢 Future |
| **Phase 7** | Mode équipe / Pomodoros collaboratifs | 🟢 Future |

---

### Dépendances externes

| Service | Utilisation | Criticité | Fallback |
|---------|-------------|-----------|----------|
| **Azure SQL Database** | Persistence utilisateurs/sessions | 🔴 Critique | Aucun — app inutilisable si down |
| **Azure App Service** | Hébergement backend API | 🔴 Critique | Aucun |
| **Azure Static Web Apps** | Hébergement frontend + CDN | 🔴 Critique | Aucun |
| **Browser localStorage** | Stockage mode invité | 🟠 Important | Mode authentifié obligatoire si désactivé |
| **Browser Notifications API** | Notifications fin de session | 🟡 Nice-to-have | Fallback visuel uniquement |
| **Browser Audio API** | Lecture sons notification | 🟡 Nice-to-have | Mode silencieux |

---

### Conformité et RGPD

| Aspect | Statut | Actions requises |
|--------|--------|------------------|
| **Collecte de données** | Username + PIN uniquement | ✅ Minimal |
| **Consentement** | ⚠️ Pas de bannière cookies | Ajouter si tracking analytics |
| **Droit à l'oubli** | ⚠️ Pas de endpoint DELETE `/api/users/me` | Implémenter suppression compte |
| **Export de données** | ❌ Pas de endpoint GET `/api/users/me/export` | Implémenter export JSON sessions |
| **Politique de confidentialité** | ❌ Aucune page légale | Créer page `/privacy-policy` |
| **Chiffrement** | ✅ HTTPS en prod, BCrypt pour PINs | Conforme |
| **Rétention de données** | ⚠️ Pas de politique définie | Définir durée de conservation |

---

### Glossaire technique

| Terme | Définition |
|-------|------------|
| **Pomodoro** | Session de travail focus de 25 minutes par défaut |
| **Short Break** | Pause courte de 5 minutes entre pomodoros |
| **Long Break** | Pause longue de 15 minutes tous les N pomodoros |
| **Session** | Enregistrement d'une période de temps (pomodoro, short_break, long_break) |
| **JWT** | JSON Web Token — token d'authentification stateless |
| **PIN** | Code numérique à 6 chiffres utilisé comme mot de passe |
| **Dapper** | Micro-ORM léger pour .NET avec SQL brut |
| **Pinia** | Store management pour Vue 3 (successeur de Vuex) |
| **Radix Vue** | Bibliothèque de composants headless accessibles |
| **localStorage** | API navigateur pour stockage clé-valeur persistant |
| **BCrypt** | Algorithme de hachage adaptatif pour passwords |
| **CORS** | Cross-Origin Resource Sharing — politique de sécurité HTTP |
