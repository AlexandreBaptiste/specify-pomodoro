# Instructions de développement - Pomodoro Timer

Ce document définit les conventions et standards de codage pour le projet Pomodoro Timer (Backend ASP.NET Core 9 + Frontend Vue 3). Ces instructions guident GitHub Copilot et les développeurs pour maintenir la cohérence du code.

---

## ✨ Style de code et conventions de nommage

### Backend (.NET / C#)
- **Conventions de nommage** :
  - Classes, méthodes, propriétés : `PascalCase` (ex: `PomodoroSession`, `GetUserSettings()`)
  - Variables locales, paramètres : `camelCase` (ex: `userId`, `sessionCount`)
  - Constantes : `PascalCase` (ex: `TokenExpirationDays`)
  - Interfaces : préfixe `I` (ex: `ISessionService`)
- **Organisation des fichiers** :
  - 1 classe par fichier
  - Nom du fichier = nom de la classe
  - Organisation en dossiers logiques : `Controllers/`, `Services/`, `Models/`, `BusinessObjects/`
- **Style de code** :
  - Utiliser les déclarations `using` implicites (C# 10+)
  - Préférer les expressions lambda concises : `user => user.Id == userId`
  - Utiliser `var` uniquement quand le type est évident : `var user = await GetUserAsync()`
  - Accolades sur nouvelle ligne (style Allman)
  - Indentation : 4 espaces

### Frontend (Vue 3 / TypeScript)
- **Conventions de nommage** :
  - Composants Vue : `PascalCase` avec suffixe `.vue` (ex: `TimerDisplay.vue`)
  - Fonctions, variables : `camelCase` (ex: `startSession`, `currentTime`)
  - Constantes : `SCREAMING_SNAKE_CASE` (ex: `DEFAULT_WORK_DURATION`)
  - Types/Interfaces TypeScript : `PascalCase` (ex: `UserSettings`, `SessionResponse`)
- **Composition API** :
  - Toujours utiliser `<script setup lang="ts">`
  - Préférer `ref()` pour valeurs primitives, `reactive()` pour objets complexes
  - Déclarer les props avec `defineProps<Props>()`
  - Organiser le code : imports → refs/reactive → computed → fonctions → lifecycle hooks
- **Style de code** :
  - Indentation : 2 espaces
  - Guillemets simples `'` pour strings
  - Points-virgules optionnels mais cohérents
  - Utiliser `const` par défaut, `let` uniquement si réaffectation
- **Tailwind CSS** :
  - Classes utilitaires directement dans les templates
  - Ordre recommandé : layout → spacing → sizing → colors → typography → effects

### Base de données (SQL Server)
- **Conventions de nommage** :
  - Tables : `snake_case` (ex: `users`, `pomodoro_sessions`)
  - Colonnes : `snake_case` (ex: `user_id`, `created_at`)
  - Clés primaires : toujours nommées `id` (type UNIQUEIDENTIFIER pour users, INT IDENTITY pour sessions)
  - Clés étrangères : format `{table}_id` (ex: `user_id`)
- **Standards** :
  - Toujours inclure `created_at DATETIME2 DEFAULT SYSDATETIME()`
  - Toujours inclure `updated_at DATETIME2 DEFAULT SYSDATETIME()`
  - Utiliser `NVARCHAR` pour texte Unicode (ex: `NVARCHAR(6)` pour PIN)

---

## 📐 Architecture et patterns recommandés

### Architecture globale
- **Séparation backend/frontend** : API REST backend + SPA frontend, déployés séparément
- **Communication** : JSON via HTTP, axios côté frontend
- **Authentification** : JWT Bearer tokens avec expiration 30 jours
- **État** : Pinia stores côté frontend (`auth.ts`, `settings.ts`, `timer.ts`)

### Backend (.NET)
- **Pattern Repository INTERDIT** : Ne PAS créer de couche Repository, utiliser Dapper directement dans les services
- **Accès données** : 
  - **Dapper uniquement** : `connection.QueryAsync<T>()`, `connection.ExecuteAsync()`
  - **JAMAIS Entity Framework** : Ce projet n'utilise PAS Entity Framework Core
- **Architecture en couches** :
  ```
  Controllers → Interfaces (IService) → Services (logique métier + Dapper) → Database
  ```
- **Injection de dépendances** :
  - Services enregistrés dans `Program.cs` : `builder.Services.AddScoped<ISessionService, SessionService>()`
  - Injecter `IDbConnection` (SQL Server) dans les constructeurs
- **Gestion des erreurs** :
  - Utiliser des try-catch dans les services
  - Retourner des codes HTTP appropriés : 200 (OK), 201 (Created), 400 (Bad Request), 401 (Unauthorized), 404 (Not Found)
  - Éviter les exceptions pour la logique métier (ex: `if (user == null) return NotFound()`)

### Frontend (Vue 3)
- **Composition API obligatoire** :
  - `<script setup>` pour tous les composants
  - Composables réutilisables dans `composables/` (si nécessaire)
- **Pinia stores** :
  - 1 store par domaine : `auth`, `settings`, `timer`
  - Pattern : `state` → `getters` → `actions`
  - Persister `auth.token` dans `localStorage` pour authentification
- **Routing** :
  - Vue Router avec navigation guards pour routes protégées
  - Vérifier `authStore.isAuthenticated` avant accès aux vues protégées
- **API client** :
  - Centraliser les appels API dans `src/api/` (ex: `auth.ts`, `sessions.ts`)
  - Utiliser axios avec intercepteur pour JWT : `headers: { Authorization: 'Bearer ' + token }`
- **Composants** :
  - Préférer petits composants réutilisables
  - Props typées avec TypeScript
  - Événements explicites via `defineEmits<{ eventName: [param: Type] }>()`

### Sécurité de l'architecture
- **PIN à 6 chiffres** :
  - Validation Regex : `^\d{6}$`
  - Hashage avec BCrypt (12 rounds minimum)
  - Jamais stocker de PIN en clair
- **JWT** :
  - Payload minimal : `{ userId, sub: username, exp }`
  - Expiration : 30 jours (configurable dans `appsettings.json`)
  - Signature avec clé secrète forte (256+ bits)
- **CORS** :
  - Configurer `AllowedOrigins` dans `appsettings.json`
  - Autoriser uniquement les domaines de production et développement

---

## 🧪 Standards de test

### Backend (.NET)
- **Framework recommandé** : xUnit + Moq + FluentAssertions
- **Structure** :
  - Projet de test : `PomodoroTimer.Tests.csproj` dans `/backend/tests/`
  - Organisation miroir : `Controllers/`, `Services/`, `Models/`
  - Convention de nommage : `{ClasseTestée}Tests.cs`
- **Patterns de test** :
  - Arrange-Act-Assert
  - Mocker les interfaces (`Mock<ISessionService>`)
  - 1 classe de test par classe testée
  - Noms de méthodes explicites : `Should_ReturnUnauthorized_When_InvalidCredentials()`
- **Couverture** :
  - Controllers : tester tous les status codes (200, 400, 401, 404)
  - Services : tester logique métier + cas limites
  - Validators : tester regex PIN, formats email, etc.
- **Tests d'intégration** :
  - Utiliser `WebApplicationFactory<Program>`
  - Base de données in-memory ou conteneur Docker SQL Server

### Frontend (Vue 3)
- **Framework recommandé** : Vitest + Vue Test Utils
- **Structure** :
  - Tests à côté des composants : `Timer.vue` → `Timer.spec.ts`
  - Tests stores dans `/src/stores/__tests__/`
- **Patterns de test** :
  - Monter composants avec `mount(Component, { props, global })`
  - Tester interactions utilisateur : clicks, saisies
  - Vérifier émissions d'événements : `expect(wrapper.emitted('start')).toBeTruthy()`
- **Couverture** :
  - Composants : logique de rendu + interactions
  - Stores : actions + getters
  - API clients : mocker axios avec `vi.mock('axios')`

### Standards généraux
- **Commande de test** : 
  - Backend : `dotnet test`
  - Frontend : `npm run test`
- **CI/CD** : Exécuter tests automatiquement avant déploiement
- **Couverture minimale** : 70% pour logique critique (authentification, sessions)

---

## 📄 Conventions de documentation

### Code documentation

#### Backend (.NET)
- **XML Comments** pour méthodes publiques :
  ```csharp
  /// <summary>
  /// Crée une nouvelle session de pomodoro pour l'utilisateur.
  /// </summary>
  /// <param name="request">Données de la session (durée, type)</param>
  /// <param name="userId">ID de l'utilisateur authentifié</param>
  /// <returns>Session créée avec ID généré</returns>
  public async Task<SessionResponse> CreateSessionAsync(SessionRequest request, Guid userId)
  ```
- **Commentaires inline** : uniquement pour logique complexe non évidente
- **README dans chaque dossier** : expliquer le rôle des services/controllers si nécessaire

#### Frontend (Vue)
- **JSDoc pour fonctions complexes** :
  ```typescript
  /**
   * Démarre une nouvelle session de travail
   * @param duration - Durée en minutes
   * @returns Promise<void>
   */
  async function startWorkSession(duration: number): Promise<void> {
    // ...
  }
  ```
- **Commentaires de composant** :
  ```vue
  <!--
   * TimerDisplay - Affiche le temps restant de la session en cours
   * Props: currentSeconds (number), isPaused (boolean)
   * Emits: pause, resume, stop
  -->
  ```
- **Typage TypeScript** : préférer types explicites aux commentaires

### Documentation projet
- **README.md** : point d'entrée principal (installation, build, exécution, architecture)
- **docs/product-requirements.md** : spécifications fonctionnelles détaillées
- **CHANGELOG.md** : tracer les modifications par version
- **API documentation** : Swagger/OpenAPI généré automatiquement (`/swagger` en dev)

### Git conventions
- **Commits** :
  - Format : `type(scope): description`
  - Types : `feat`, `fix`, `docs`, `style`, `refactor`, `test`, `chore`
  - Exemples : 
    - `feat(auth): ajouter endpoint de connexion par PIN`
    - `fix(timer): corriger calcul du temps écoulé`
    - `docs(readme): mettre à jour instructions de déploiement`
- **Branches** :
  - `main` : production stable
  - `develop` : intégration continue
  - Features : `feature/add-statistics-endpoint`
  - Fixes : `fix/timer-pause-issue`
- **Pull Requests** :
  - Titre clair : "Ajout de l'authentification par PIN à 6 chiffres"
  - Description : contexte, changements, tests effectués
  - Lien vers issue GitHub si applicable

---

## ♿ Accessibilité et performances

### Accessibilité (A11y)

#### Frontend
- **Navigation clavier** :
  - Tous les boutons accessibles via Tab
  - Ordre de tabulation logique
  - Focus visible avec `focus:ring-2 focus:ring-blue-500`
- **ARIA** :
  - Labels explicites : `<button aria-label="Démarrer le minuteur">`
  - États dynamiques : `aria-live="polite"` pour annonces timer
  - Rôles sémantiques : `<main>`, `<nav>`, `<section>`
- **Contraste** :
  - Ratio minimum 4.5:1 (texte normal)
  - Ratio minimum 3:1 (texte large)
  - Utiliser Tailwind classes accessibility-friendly
- **Responsive** :
  - Design mobile-first
  - Breakpoints Tailwind : `sm:`, `md:`, `lg:`, `xl:`
  - Texte lisible sur petits écrans (min 16px)

#### Backend
- **Messages d'erreur clairs** :
  - Éviter codes techniques : "PIN invalide" plutôt que "401 Unauthorized"
  - Internationalisation future : structurer messages pour i18n
- **API responses cohérentes** :
  ```json
  {
    "success": true,
    "data": {...},
    "message": "Session créée avec succès"
  }
  ```

### Performances

#### Frontend
- **Optimisations Vue** :
  - `v-memo` pour listes longues
  - `computed` au lieu de méthodes pour calculs réutilisés
  - Lazy loading routes : `component: () => import('./views/ProfileView.vue')`
- **Bundle size** :
  - Vite code-splitting automatique
  - Auditer avec `npm run build -- --report`
  - Éviter imports entiers : `import { ref } from 'vue'` (pas `import * as Vue`)
- **Images** :
  - Formats modernes : WebP, AVIF
  - Lazy loading : `loading="lazy"`
  - Dimensions explicites pour éviter layout shift
- **Caching** :
  - Service Worker pour PWA (future)
  - `localStorage` pour données user non sensibles (settings UI)

#### Backend
- **Requêtes Dapper** :
  - Utiliser `QueryAsync` au lieu de `Query` (async obligatoire)
  - Sélectionner uniquement colonnes nécessaires : `SELECT id, username FROM users`
  - Éviter N+1 queries : joindre tables si besoin
- **Caching** :
  - `IMemoryCache` pour données fréquentes (user settings)
  - Invalidation sur update/delete
- **Connection pooling** :
  - SQL Server connection pooling activé par défaut
  - Toujours disposer des connexions (Dapper gère automatiquement)
- **Pagination** :
  - Ne jamais retourner toutes les sessions
  - Paramètres : `?page=1&size=20`
  - Objet `Pagination<T>` pour réponses paginées

#### Base de données
- **Indexes** :
  - Index sur `users.username` (recherche login)
  - Index sur `pomodoro_sessions.user_id` (filtrage par user)
  - Index sur `pomodoro_sessions.start_time` (tri chronologique)
- **Requêtes optimisées** :
  - Éviter `SELECT *`
  - Utiliser `TOP` pour limiter résultats
  - Filtrer côté SQL, pas côté application

---

## 🔒 Sécurité et bonnes pratiques

### Authentification & Authorization
- **PIN à 6 chiffres** :
  - ✅ Validation : Regex `^\d{6}$` côté frontend ET backend
  - ✅ Hashage : BCrypt avec salt (12 rounds minimum)
  - ❌ Jamais stocker PIN en clair
  - ❌ Jamais logger le PIN (même en dev)
- **JWT** :
  - ✅ Signer avec clé secrète forte (config `appsettings.json : JwtSettings:Secret`)
  - ✅ Expiration 30 jours (configurable)
  - ✅ Refresh tokens pour sessions longues (future feature)
  - ❌ Ne pas stocker données sensibles dans payload
  - ❌ Ne jamais exposer la clé secrète (gitignore `appsettings.json` local)
- **Authorization** :
  - Attribut `[Authorize]` sur tous les endpoints sauf `/auth/*`
  - Vérifier `userId` JWT correspond à ressource demandée
  - Interdire accès aux données d'autres users

### Protection données
- **Chiffrement** :
  - HTTPS obligatoire en production (Azure App Service)
  - Connexion SQL Server chiffrée (`Encrypt=True` dans connection string)
- **Secrets management** :
  - Variables d'environnement pour production (Azure App Service Configuration)
  - `.env` pour développement local (gitignored)
  - Jamais de secrets hardcodés dans le code
- **GDPR compliance** :
  - Endpoint `/users/{id}` DELETE pour suppression compte
  - Cascade delete sessions liées
  - Logs anonymisés (pas de PII)

### Validation & Sanitization
- **Backend** :
  - Valider TOUS les inputs (DTOs avec DataAnnotations)
  - Sanitiser strings pour éviter SQL injection (Dapper parameterized queries)
  - Rate limiting sur endpoints sensibles (ex: login)
- **Frontend** :
  - Validation formulaires avant envoi
  - Échapper contenu user-generated (Vue le fait automatiquement)
  - CSP headers pour limiter scripts inline

### Gestion des erreurs sécurisée
- **Ne jamais exposer** :
  - Stack traces en production
  - Messages d'erreur SQL détaillés
  - Chemins serveur
- **Logs sécurisés** :
  - Logger tentatives login échouées (détection brute force)
  - Logger modifications de settings sensibles
  - Rotation des logs (éviter logs illimités)

### Dépendances
- **Backend** :
  - Mettre à jour NuGet packages régulièrement
  - Scanner vulnérabilités : `dotnet list package --vulnerable`
- **Frontend** :
  - Mettre à jour npm packages : `npm audit fix`
  - Utiliser lockfile (`package-lock.json`) pour reproductibilité

---

## 💬 Ton et style de communication du code

### Principes généraux
- **Clarté avant concision** : préférer code lisible à code "clever"
- **Noms auto-descriptifs** : `calculateRemainingTime()` plutôt que `calc()`
- **Éviter abréviations obscures** : `user` OK, `usr` NON
- **Consistance avant tout** : suivre patterns existants dans le codebase

### Messages utilisateur (frontend)
- **Ton chaleureux et encourageant** :
  - ✅ "Bravo ! Session terminée 🎉"
  - ✅ "Prêt pour une pause ?"
  - ❌ "Erreur 500"
  - ❌ "Opération échouée"
- **Erreurs pédagogiques** :
  - ✅ "Le code PIN doit contenir exactement 6 chiffres"
  - ❌ "Invalid input format"
- **Feedbacks immédiats** :
  - Toasts pour actions réussies
  - Messages d'erreur inline sur formulaires

### Commentaires de code
- **Expliquer le POURQUOI, pas le QUOI** :
  ```csharp
  // ✅ Bon : On hash le PIN pour ne jamais le stocker en clair (RGPD)
  var hashedPin = BCrypt.HashPassword(request.Pin);
  
  // ❌ Mauvais : Hash the PIN
  var hashedPin = BCrypt.HashPassword(request.Pin);
  ```
- **Documenter décisions techniques** :
  ```typescript
  // On utilise ref() plutôt que reactive() car les primitives
  // ne sont pas réactives dans reactive() (Vue 3 limitation)
  const timerSeconds = ref(0)
  ```
- **TODOs explicites** :
  ```typescript
  // TODO (2025-01): Ajouter internationalisation (i18n) pour messages
  const message = "Session démarrée"
  ```

### Commit messages & PRs
- **Commits atomiques** : 1 changement logique par commit
- **Messages descriptifs** :
  - ✅ `feat(timer): ajouter notification sonore en fin de session`
  - ❌ `update`
- **PRs bien structurées** :
  - Contexte : pourquoi ce changement ?
  - Changements : qu'est-ce qui a été modifié ?
  - Tests : comment a-t-on vérifié ?
  - Screenshots si changement UI

---

## 🌍 Considérations multi-linguales

### État actuel
- **Langue principale** : Français 🇫🇷
  - Interface utilisateur en français
  - Documentation technique en français
  - Messages d'erreur en français
- **Code** : Anglais
  - Noms de variables, fonctions, classes en anglais
  - Commentaires techniques en français
  - Types TypeScript en anglais

### Préparation i18n future

#### Frontend (Vue)
- **Structure recommandée** :
  ```
  src/
    locales/
      fr-FR.json
      en-US.json
    plugins/
      i18n.ts
  ```
- **Librairie** : Vue I18n v9
- **Pattern** :
  ```typescript
  // Au lieu de :
  const message = "Bienvenue"
  
  // Préparer :
  const { t } = useI18n()
  const message = t('welcome.message')
  ```
- **Clés de traduction** :
  - Format dot-notation : `timer.start`, `auth.login`, `errors.invalidPin`
  - Grouper par feature/domaine

#### Backend (.NET)
- **Ressources** :
  - Utiliser `Resources.resx` pour messages
  - Pattern : `Resources.Authentication.InvalidPin`
- **Accept-Language header** :
  - Détecter langue préférée utilisateur
  - Répondre dans langue demandée si disponible
- **API responses** :
  ```json
  {
    "message": "Invalid PIN format",
    "messageKey": "errors.auth.invalidPin",
    "lang": "en-US"
  }
  ```

#### Base de données
- **Données translatables** :
  - Actuellement : pas de contenu user-generated multilingue
  - Future : table `translations` si besoin
- **Formats régionaux** :
  - Dates : toujours stocker en UTC (`DATETIME2`)
  - Nombres : format invariant en DB

#### Considérations culturelles
- **Dates/Heures** :
  - Afficher en heure locale utilisateur (frontend)
  - Stocker en UTC (backend)
  - Format français : `dd/MM/yyyy HH:mm`
- **Durées** :
  - Affichage : "25 min" (français), "25 mins" (anglais)
  - Configurable dans settings
- **Notifications** :
  - Adapter ton selon culture (français plus formel, anglais casual OK)

### Bonnes pratiques
- **Éviter hardcoded strings** :
  ```vue
  <!-- ❌ Mauvais -->
  <button>Démarrer</button>
  
  <!-- ✅ Bon (prêt pour i18n) -->
  <button>{{ t('timer.start') }}</button>
  ```
- **Noms variables agnostiques** :
  ```typescript
  // ✅ Bon
  const workDuration = 25
  
  // ❌ Mauvais (assume français)
  const duréeTravail = 25
  ```
- **Commentaires de code** :
  - Garder en français pour cohérence équipe actuelle
  - Si contributeurs internationaux futurs : migrer vers anglais

---

## 🚀 Utilisation de ces instructions

### Pour GitHub Copilot
- Ces instructions guident les suggestions de code
- Copilot respecte conventions de nommage et patterns
- Favorise solutions sécurisées et performantes

### Pour les développeurs
- **Référence** : consulter avant d'écrire du code
- **PR reviews** : vérifier conformité aux standards
- **Onboarding** : premier document à lire pour nouveaux contributeurs

### Évolution du document
- **Maintenir à jour** : adapter si nouvelles technologies
- **Proposer améliorations** : PR sur ce fichier bienvenues
- **Documenter exceptions** : justifier si écart nécessaire

---

**Version** : 1.0  
**Dernière mise à jour** : 2025-01  
**Auteurs** : Équipe Pomodoro Timer