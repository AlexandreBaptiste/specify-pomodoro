# Analyse de Sécurité - Pomodoro Timer

Ce prompt guide l'analyse de sécurité complète du projet Pomodoro Timer (Backend ASP.NET Core 9 + Frontend Vue 3).

---

## 🎯 Objectif

Identifier et analyser les vulnérabilités de sécurité potentielles dans :
- Backend : ASP.NET Core API (authentification JWT, validation, accès données)
- Frontend : Vue 3 SPA (gestion tokens, validation client, XSS)
- Base de données : SQL Server (injection SQL, permissions)
- Infrastructure : Configuration, secrets, déploiement Azure

---

## 📋 Checklist de Sécurité

### 🔐 Authentification & Authorization

#### Backend (ASP.NET Core)

**Vérifier :**
- [ ] **PIN à 6 chiffres** : Regex `^\d{6}$` validée côté backend ET frontend
- [ ] **Hashage BCrypt** : Minimum 12 rounds (vérifier dans code)
  ```csharp
  // ✅ BON
  BCrypt.Net.BCrypt.HashPassword(pin, 12);
  
  // ❌ MAUVAIS
  BCrypt.Net.BCrypt.HashPassword(pin); // Default peut être < 12
  ```
- [ ] **Jamais de PIN en clair** : Vérifier aucun logging de PIN
- [ ] **JWT sécurisé** :
  - Clé secrète >= 256 bits
  - Expiration configurée (30 jours max)
  - Signature HMACSHA256 minimum
  - Validation issuer/audience
- [ ] **Attribut [Authorize]** sur tous endpoints sauf `/auth/*`
- [ ] **Vérification userId** : JWT userId correspond aux ressources demandées
  ```csharp
  // ✅ BON
  var userIdFromToken = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
  if (session.UserId != Guid.Parse(userIdFromToken))
      return Forbid();
  
  // ❌ MAUVAIS : Autoriser accès aux données d'autres users
  var session = await _service.GetSessionAsync(sessionId);
  return Ok(session); // Pas de vérification ownership
  ```

**Commandes d'analyse :**
```bash
# Rechercher PIN en clair dans logs
cd backend
grep -r "Pin" --include="*.cs" | grep -v "PinHash"

# Vérifier configuration JWT
cat backend/PomodoroTimer.Api/appsettings.json | grep -A5 "JwtSettings"

# Vérifier attributs [Authorize]
grep -r "\[HttpGet\]\|\[HttpPost\]\|\[HttpPut\]\|\[HttpDelete\]" backend/PomodoroTimer.Api/Controllers --include="*.cs" -A2 | grep -v "Authorize"
```

#### Frontend (Vue 3)

**Vérifier :**
- [ ] **Token JWT stocké sécurisé** : localStorage OK pour non-sensible, sinon httpOnly cookies
- [ ] **Validation PIN client** : Regex avant envoi API
- [ ] **Navigation guards** : Routes protégées vérifient authentification
  ```typescript
  // ✅ BON
  router.beforeEach((to, from, next) => {
    if (to.meta.requiresAuth && !authStore.isAuthenticated) {
      next({ name: 'login' })
    }
  })
  ```
- [ ] **Intercepteur axios 401** : Logout automatique si token expiré
- [ ] **Pas de données sensibles dans URL** : Utiliser POST body
- [ ] **Clear tokens au logout** : Supprimer de localStorage ET stores

**Commandes d'analyse :**
```bash
cd frontend
# Vérifier validation PIN
grep -r "^\d{6}" --include="*.vue" --include="*.ts"

# Vérifier gestion tokens
grep -r "localStorage" --include="*.ts" | grep -i "token\|password\|pin"

# Vérifier routes protégées
cat src/router/index.ts | grep -A3 "requiresAuth"
```

---

### 🛡️ Injection SQL & Data Access

#### Backend (Dapper)

**Vérifier :**
- [ ] **AUCUNE concatenation SQL** : Toujours paramètres Dapper
  ```csharp
  // ✅ BON
  const string sql = "SELECT * FROM users WHERE username = @Username";
  await connection.QueryAsync<User>(sql, new { Username = username });
  
  // ❌ TRÈS DANGEREUX
  var sql = $"SELECT * FROM users WHERE username = '{username}'";
  await connection.QueryAsync<User>(sql);
  ```
- [ ] **Validation inputs** : DataAnnotations sur DTOs
- [ ] **Paramètres typés** : Pas de dynamic/object pour Dapper params
- [ ] **Stored procedures (si utilisées)** : Paramètres uniquement

**Scanner injections SQL :**
```bash
cd backend
# Rechercher concatenations SQL suspectes
grep -r '\$".*SELECT\|UPDATE\|DELETE\|INSERT' --include="*.cs"

# Vérifier paramètres Dapper
grep -r "QueryAsync\|ExecuteAsync" --include="*.cs" -A2 | grep -v "@"
```

#### Base de Données

**Vérifier :**
- [ ] **Principe du moindre privilège** : User app pas admin DB
- [ ] **Pas de DROP/ALTER** pour user app
- [ ] **Contraintes CHECK** : Validation au niveau DB
  ```sql
  -- ✅ BON
  CONSTRAINT chk_sessions_type CHECK (session_type IN ('work', 'shortBreak', 'longBreak'))
  ```
- [ ] **Foreign keys CASCADE** : Éviter orphelins

**Audit DB :**
```sql
-- Lister permissions user app
SELECT * FROM sys.database_permissions WHERE grantee_principal_id = USER_ID('pomodoro_app');

-- Vérifier contraintes
SELECT * FROM INFORMATION_SCHEMA.CHECK_CONSTRAINTS;
```

---

### 🚫 XSS & CSRF

#### Frontend (Vue 3)

**Vérifier :**
- [ ] **Échappement automatique** : Vue échappe par défaut `{{ }}` (OK)
- [ ] **v-html interdit** : Jamais utiliser sauf contenu sanitizé
  ```vue
  <!-- ❌ DANGEREUX -->
  <div v-html="userInput"></div>
  
  <!-- ✅ BON -->
  <div>{{ userInput }}</div>
  ```
- [ ] **CSP headers** : Content Security Policy configuré
- [ ] **CORS strict** : AllowedOrigins limité aux domaines autorisés

**Scanner XSS potentiels :**
```bash
cd frontend
# Rechercher v-html (potentiel XSS)
grep -r "v-html" --include="*.vue"

# Vérifier innerHTML (dangereux)
grep -r "innerHTML" --include="*.ts" --include="*.vue"
```

#### Backend (ASP.NET Core)

**Vérifier :**
- [ ] **CORS configuré** : `appsettings.json : AllowedOrigins`
  ```json
  {
    "AllowedOrigins": [
      "http://localhost:5000",
      "https://prod-domain.com"
    ]
  }
  ```
- [ ] **Pas de AllowAnyOrigin** en production
- [ ] **ValidateAntiForgeryToken** (si cookies httpOnly)

**Configuration CORS :**
```csharp
// ✅ BON : Origins spécifiques
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins(configuration.GetSection("AllowedOrigins").Get<string[]>()!)
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// ❌ DANGEREUX : AllowAnyOrigin en prod
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy => policy.AllowAnyOrigin());
});
```

---

### 🔒 Secrets & Configuration

**Vérifier :**
- [ ] **Aucun secret hardcodé** : Grep strings suspectes
- [ ] **appsettings.json** gitignored (local)
- [ ] **Variables d'environnement** : Production utilise Azure App Settings
- [ ] **Connection strings** chiffrées en transit (`Encrypt=True`)
- [ ] **.env** gitignored (frontend)
- [ ] **Pas de tokens dans code** : GitHub Actions secrets

**Scanner secrets :**
```bash
# Rechercher patterns de secrets
cd backend
grep -r "password\|secret\|key" --include="*.cs" --include="*.json" | grep -v "@"

# Vérifier .gitignore
cat .gitignore | grep "appsettings\|.env"

# Historique Git (fuites passées)
git log --all --full-history --source -- '*appsettings*.json'
```

**Outils recommandés :**
- [GitGuardian](https://www.gitguardian.com/) : Scan secrets dans repos
- [TruffleHog](https://github.com/trufflesecurity/trufflehog) : Detect secrets

---

### 🌐 HTTPS & Transport

**Vérifier :**
- [ ] **HTTPS obligatoire** : Production force HTTPS
  ```csharp
  // ✅ BON
  app.UseHttpsRedirection();
  app.UseHsts(); // Production uniquement
  ```
- [ ] **SQL Server chiffré** : Connection string `Encrypt=True`
- [ ] **TLS 1.2+** : Pas de protocols obsolètes
- [ ] **Certificats valides** : Azure App Service (auto-renew)

**Configuration Azure :**
```bash
# Vérifier HTTPS Azure
az webapp show --name pomodoro-backend --resource-group rg-pomodoro --query "httpsOnly"

# Forcer HTTPS
az webapp update --name pomodoro-backend --resource-group rg-pomodoro --set httpsOnly=true
```

---

### 📦 Dépendances & Vulnérabilités

#### Backend (.NET)

**Vérifier :**
- [ ] **Packages à jour** : Scan vulnérabilités
- [ ] **Dapper latest** : 2.1.35+ (fix CVE connus)
- [ ] **BCrypt.Net-Next** : 4.0.3+ (fix timing attacks)

**Commandes :**
```bash
cd backend
# Scanner vulnérabilités NuGet
dotnet list package --vulnerable --include-transitive

# Mettre à jour packages
dotnet add package Dapper --version 2.1.35
dotnet add package BCrypt.Net-Next --version 4.0.3
```

#### Frontend (npm)

**Vérifier :**
- [ ] **Packages à jour** : npm audit
- [ ] **Vue 3.5+** : Fixes XSS CVE
- [ ] **Vite 7+** : Fixes build vulnerabilities
- [ ] **Axios latest** : Fixes SSRF

**Commandes :**
```bash
cd frontend
# Audit npm
npm audit

# Fixer vulnérabilités auto
npm audit fix

# Fixer breaking changes (attention)
npm audit fix --force

# Mettre à jour specifiques
npm update vue@latest axios@latest
```

---

### 🔍 Logging & Monitoring

**Vérifier :**
- [ ] **Pas de PII dans logs** : Jamais logger PIN, tokens complets
  ```csharp
  // ✅ BON
  _logger.LogInformation("Login attempt for user {Username}", username);
  
  // ❌ MAUVAIS
  _logger.LogInformation("Login attempt: {Username} with PIN {Pin}", username, pin);
  ```
- [ ] **Logs structurés** : ILogger avec paramètres
- [ ] **Erreurs 500 génériques** : Pas de stack traces en production
- [ ] **Rate limiting** : Limiter tentatives login
- [ ] **Monitoring** : Azure Application Insights pour incidents

**Configuration logging :**
```json
// appsettings.Production.json
{
  "Logging": {
    "LogLevel": {
      "Default": "Warning",
      "Microsoft.AspNetCore": "Warning"
    }
  }
}
```

---

### 🚀 Déploiement & Infrastructure

#### Azure App Service

**Vérifier :**
- [ ] **Always On** : Éviter cold starts (si plan non-Free)
- [ ] **Managed Identity** : Accès ressources sans credentials
- [ ] **Network isolation** : VNet si sensible
- [ ] **Backups configurés** : Données et DB
- [ ] **Monitoring actif** : Alertes sur erreurs 500

#### Azure SQL Database

**Vérifier :**
- [ ] **Firewall rules** : IP whitelisting strict
- [ ] **Azure AD auth** : Si possible (vs SQL auth)
- [ ] **Encryption at rest** : Transparent Data Encryption (TDE)
- [ ] **Point-in-time restore** : Activé
- [ ] **Auditing logs** : Azure SQL Auditing

**Commandes Azure :**
```bash
# Lister règles firewall
az sql server firewall-rule list --resource-group rg-pomodoro --server sql-pomodoro

# Activer TDE (si pas déjà)
az sql db tde set --resource-group rg-pomodoro --server sql-pomodoro --database pomodoroDb --status Enabled

# Activer auditing
az sql server audit-policy update --resource-group rg-pomodoro --name sql-pomodoro --state Enabled
```

---

## 🛠️ Outils d'Analyse Automatisée

### Backend (.NET)

```bash
# Security Code Scan (Roslyn analyzer)
dotnet add package SecurityCodeScan.VS2019

# SonarQube / SonarCloud
dotnet tool install --global dotnet-sonarscanner
dotnet sonarscanner begin /k:"pomodoro-timer"
dotnet build
dotnet sonarscanner end

# OWASP Dependency Check
dotnet tool install --global dotnet-retire
dotnet retire
```

### Frontend (npm)

```bash
# ESLint Security Plugin
npm install --save-dev eslint-plugin-security
# Ajouter dans .eslintrc.js : plugins: ['security']

# npm audit (built-in)
npm audit --json > audit-report.json

# Snyk (gratuit pour projets open-source)
npm install -g snyk
snyk test
snyk monitor
```

### Scan Complet

```bash
# OWASP ZAP (scan dynamique)
docker run -t owasp/zap2docker-stable zap-baseline.py -t https://pomodoro-frontend.azurestaticapps.net

# SonarQube (scan statique)
docker run -d --name sonarqube -p 9000:9000 sonarqube:latest
# Configurer projet et scanner
```

---

## 📊 Rapport de Sécurité

### Template Rapport

```markdown
# Rapport d'Analyse de Sécurité - Pomodoro Timer
**Date** : [DATE]  
**Version** : [VERSION]  
**Analyste** : [NOM]

## Résumé Exécutif
- **Vulnérabilités Critiques** : X
- **Vulnérabilités Hautes** : X
- **Vulnérabilités Moyennes** : X
- **Recommandations Urgentes** : X

## Vulnérabilités Identifiées

### 🔴 CRITIQUE : [Titre]
- **Localisation** : [Fichier:Ligne]
- **Description** : [Explication]
- **Impact** : [Conséquences]
- **Exploit PoC** : [Si applicable]
- **Remédiation** : [Solution]
- **Priorité** : Immédiat

### 🟠 HAUTE : [Titre]
...

### 🟡 MOYENNE : [Titre]
...

## Conformité OWASP Top 10 (2021)

| Risque | Statut | Notes |
|--------|--------|-------|
| A01 - Broken Access Control | ✅ OK | JWT + userId checks |
| A02 - Cryptographic Failures | ✅ OK | BCrypt 12 rounds, HTTPS |
| A03 - Injection | ✅ OK | Dapper parameterized |
| A04 - Insecure Design | ⚠️ Attention | Rate limiting manquant |
| A05 - Security Misconfiguration | ✅ OK | CORS strict |
| A06 - Vulnerable Components | ⚠️ Attention | npm audit 3 vulns |
| A07 - ID & Auth Failures | ✅ OK | JWT 30 jours, BCrypt |
| A08 - Software & Data Integrity | ✅ OK | Package lock files |
| A09 - Security Logging Failures | ⚠️ Attention | Logs non centralisés |
| A10 - SSRF | ✅ OK | Pas d'appels externes |

## Actions Recommandées

### Immédiat (< 24h)
1. [Action critique 1]
2. [Action critique 2]

### Court terme (< 1 semaine)
1. [Action haute priorité 1]
2. [Action haute priorité 2]

### Moyen terme (< 1 mois)
1. [Amélioration continue 1]
2. [Amélioration continue 2]

## Conclusion
[Synthèse générale de la posture de sécurité]
```

---

## 🎓 Ressources OWASP

- [OWASP Top 10 (2021)](https://owasp.org/www-project-top-ten/)
- [OWASP ASVS](https://owasp.org/www-project-application-security-verification-standard/) - Application Security Verification Standard
- [OWASP Cheat Sheet Series](https://cheatsheetseries.owasp.org/)
  - [Authentication](https://cheatsheetseries.owasp.org/cheatsheets/Authentication_Cheat_Sheet.html)
  - [SQL Injection Prevention](https://cheatsheetseries.owasp.org/cheatsheets/SQL_Injection_Prevention_Cheat_Sheet.html)
  - [XSS Prevention](https://cheatsheetseries.owasp.org/cheatsheets/Cross_Site_Scripting_Prevention_Cheat_Sheet.html)

---

## ✅ Checklist Finale

- [ ] Analyse authentification (JWT, PIN, BCrypt)
- [ ] Scan injection SQL (Dapper paramètres)
- [ ] Vérification XSS/CSRF (Vue, CORS)
- [ ] Audit secrets (Git, config files)
- [ ] Test HTTPS/TLS (Azure, SQL)
- [ ] Scan dépendances (dotnet, npm)
- [ ] Review logging (PII, erreurs)
- [ ] Audit infrastructure Azure
- [ ] Rapport de sécurité rédigé
- [ ] Actions correctives planifiées

---

**Note** : Cette analyse doit être effectuée régulièrement (au minimum trimestriellement) et à chaque changement majeur du code.
