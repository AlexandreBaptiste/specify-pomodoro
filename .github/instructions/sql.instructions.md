# SQL Development Instructions - Pomodoro Timer Database

Instructions spécifiques pour le développement de la base de données SQL Server.

---

## Configuration

- **SGBD** : SQL Server 2019+ (ou Azure SQL Database)
- **Accès** : Dapper (queries paramétrées uniquement)
- **Encodage** : Unicode (NVARCHAR pour texte)
- **Timezone** : UTC uniquement (DATETIME2)
- **Collation** : `SQL_Latin1_General_CP1_CI_AS` (case-insensitive)

---

## Conventions de Nommage

### Tables et Colonnes

```sql
-- Tables : snake_case, pluriel
CREATE TABLE users (...);
CREATE TABLE pomodoro_sessions (...);
CREATE TABLE user_settings (...);

-- Colonnes : snake_case
CREATE TABLE users (
    id UNIQUEIDENTIFIER PRIMARY KEY,
    username NVARCHAR(50) NOT NULL,
    pin_hash NVARCHAR(255) NOT NULL,
    created_at DATETIME2 DEFAULT SYSDATETIME(),
    updated_at DATETIME2 DEFAULT SYSDATETIME()
);

-- Clés primaires : toujours nommées "id"
id UNIQUEIDENTIFIER PRIMARY KEY
id INT IDENTITY(1,1) PRIMARY KEY

-- Clés étrangères : format {table}_id
user_id UNIQUEIDENTIFIER REFERENCES users(id)

-- Indexes : idx_{table}_{colonne(s)}
CREATE INDEX idx_users_username ON users(username);
CREATE INDEX idx_sessions_user_start ON pomodoro_sessions(user_id, start_time);

-- Contraintes : chk_{table}_{description}
CONSTRAINT chk_users_pin_length CHECK (LEN(pin_hash) > 0)

-- Default constraints : df_{table}_{colonne}
CONSTRAINT df_users_created_at DEFAULT SYSDATETIME()
```

---

## Schéma de Base de Données

### Table users

```sql
CREATE TABLE users (
    id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    username NVARCHAR(50) NOT NULL UNIQUE,
    pin_hash NVARCHAR(255) NOT NULL,
    created_at DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    updated_at DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    
    CONSTRAINT chk_users_username CHECK (LEN(username) >= 3),
    CONSTRAINT chk_users_pin_hash CHECK (LEN(pin_hash) > 0)
);

-- Index pour recherche par username (login)
CREATE UNIQUE INDEX idx_users_username ON users(username);
```

**Règles** :
- **id** : UNIQUEIDENTIFIER (GUID) pour compatibilité externe
- **username** : UNIQUE, minimum 3 caractères
- **pin_hash** : BCrypt hash du PIN (jamais PIN en clair)
- **Timestamps** : `created_at` et `updated_at` obligatoires

### Table user_settings

```sql
CREATE TABLE user_settings (
    id INT IDENTITY(1,1) PRIMARY KEY,
    user_id UNIQUEIDENTIFIER NOT NULL,
    work_duration INT NOT NULL DEFAULT 25,
    short_break_duration INT NOT NULL DEFAULT 5,
    long_break_duration INT NOT NULL DEFAULT 15,
    auto_start_breaks BIT NOT NULL DEFAULT 0,
    auto_start_pomodoros BIT NOT NULL DEFAULT 0,
    long_break_interval INT NOT NULL DEFAULT 4,
    created_at DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    updated_at DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    
    CONSTRAINT fk_settings_user FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE CASCADE,
    CONSTRAINT uk_settings_user UNIQUE (user_id),
    CONSTRAINT chk_settings_work_duration CHECK (work_duration BETWEEN 1 AND 120),
    CONSTRAINT chk_settings_short_break CHECK (short_break_duration BETWEEN 1 AND 60),
    CONSTRAINT chk_settings_long_break CHECK (long_break_duration BETWEEN 1 AND 120),
    CONSTRAINT chk_settings_interval CHECK (long_break_interval BETWEEN 2 AND 10)
);

-- Index pour recherche par user_id
CREATE INDEX idx_settings_user ON user_settings(user_id);
```

**Règles** :
- **Relation 1:1** avec users via UNIQUE constraint
- **CASCADE DELETE** : supprimer settings quand user supprimé
- **Contraintes CHECK** : valider durées réalistes
- **Valeurs par défaut** : Pomodoro standard (25-5-15)

### Table pomodoro_sessions

```sql
CREATE TABLE pomodoro_sessions (
    id INT IDENTITY(1,1) PRIMARY KEY,
    user_id UNIQUEIDENTIFIER NOT NULL,
    session_type NVARCHAR(20) NOT NULL,
    duration_minutes INT NOT NULL,
    start_time DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    end_time DATETIME2 NULL,
    completed BIT NOT NULL DEFAULT 0,
    created_at DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    updated_at DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    
    CONSTRAINT fk_sessions_user FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE CASCADE,
    CONSTRAINT chk_sessions_type CHECK (session_type IN ('work', 'shortBreak', 'longBreak')),
    CONSTRAINT chk_sessions_duration CHECK (duration_minutes BETWEEN 1 AND 120),
    CONSTRAINT chk_sessions_times CHECK (end_time IS NULL OR end_time >= start_time)
);

-- Index composé pour requêtes fréquentes
CREATE INDEX idx_sessions_user_start ON pomodoro_sessions(user_id, start_time DESC);

-- Index pour filtrer par type
CREATE INDEX idx_sessions_type ON pomodoro_sessions(session_type);

-- Index pour sessions complétées
CREATE INDEX idx_sessions_completed ON pomodoro_sessions(completed) WHERE completed = 1;
```

**Règles** :
- **id** : INT IDENTITY pour performance (sessions fréquentes)
- **session_type** : 3 valeurs possibles (work, shortBreak, longBreak)
- **start_time** : Toujours UTC
- **end_time** : NULL si session en cours
- **completed** : BIT (0 = en cours, 1 = terminée)
- **CASCADE DELETE** : supprimer sessions quand user supprimé

---

## Patterns de Requêtes Dapper

### SELECT Simple

```sql
-- ✅ BON : Colonnes explicites, paramètre Dapper
SELECT 
    id,
    username,
    created_at
FROM users
WHERE username = @Username;

-- ❌ MAUVAIS : SELECT *
SELECT * FROM users WHERE username = @Username;

-- ❌ TRÈS MAUVAIS : Concatenation (injection SQL)
SELECT * FROM users WHERE username = 'admin';
```

**Utilisation Dapper** :
```csharp
const string sql = @"
    SELECT id, username, created_at
    FROM users
    WHERE username = @Username";

var user = await connection.QuerySingleOrDefaultAsync<User>(sql, new { Username = username });
```

### INSERT avec IDENTITY (retour ID)

```sql
-- ✅ BON : OUTPUT INSERTED pour récupérer ID généré
INSERT INTO pomodoro_sessions (user_id, session_type, duration_minutes, start_time)
OUTPUT INSERTED.id
VALUES (@UserId, @SessionType, @DurationMinutes, @StartTime);
```

**Utilisation Dapper** :
```csharp
const string sql = @"
    INSERT INTO pomodoro_sessions (user_id, session_type, duration_minutes, start_time)
    OUTPUT INSERTED.id
    VALUES (@UserId, @SessionType, @DurationMinutes, @StartTime)";

var sessionId = await connection.ExecuteScalarAsync<int>(sql, new
{
    UserId = userId,
    SessionType = "work",
    DurationMinutes = 25,
    StartTime = DateTime.UtcNow
});
```

### INSERT avec UNIQUEIDENTIFIER

```sql
-- ✅ BON : GUID généré côté application
INSERT INTO users (id, username, pin_hash)
VALUES (@Id, @Username, @PinHash);
```

**Utilisation Dapper** :
```csharp
var userId = Guid.NewGuid(); // Générer côté app

const string sql = @"
    INSERT INTO users (id, username, pin_hash)
    VALUES (@Id, @Username, @PinHash)";

await connection.ExecuteAsync(sql, new
{
    Id = userId,
    Username = "john_doe",
    PinHash = hashedPin
});
```

### UPDATE avec Timestamps

```sql
-- ✅ BON : Toujours update updated_at
UPDATE user_settings
SET 
    work_duration = @WorkDuration,
    short_break_duration = @ShortBreakDuration,
    updated_at = SYSDATETIME()
WHERE user_id = @UserId;

-- ✅ BON : Update conditionnel avec CASE
UPDATE pomodoro_sessions
SET 
    completed = @Completed,
    end_time = CASE WHEN @Completed = 1 THEN SYSDATETIME() ELSE end_time END,
    updated_at = SYSDATETIME()
WHERE id = @SessionId AND user_id = @UserId;
```

### DELETE avec Vérification

```sql
-- ✅ BON : DELETE avec WHERE strict (éviter suppression accidentelle)
DELETE FROM pomodoro_sessions
WHERE id = @SessionId AND user_id = @UserId;

-- ✅ BON : CASCADE delete géré par FK
DELETE FROM users WHERE id = @UserId;
-- Supprime automatiquement user_settings et pomodoro_sessions
```

**Utilisation Dapper** :
```csharp
const string sql = "DELETE FROM pomodoro_sessions WHERE id = @SessionId AND user_id = @UserId";
var rowsAffected = await connection.ExecuteAsync(sql, new { SessionId = id, UserId = userId });

if (rowsAffected == 0)
{
    // Session non trouvée ou utilisateur non autorisé
    return false;
}
return true;
```

---

## Requêtes Complexes

### Jointure (1:1)

```sql
-- Récupérer user avec ses settings
SELECT 
    u.id AS UserId,
    u.username AS Username,
    u.created_at AS UserCreatedAt,
    s.work_duration AS WorkDuration,
    s.short_break_duration AS ShortBreakDuration,
    s.long_break_duration AS LongBreakDuration
FROM users u
LEFT JOIN user_settings s ON u.id = s.user_id
WHERE u.id = @UserId;
```

**Dapper Multi-Mapping** :
```csharp
const string sql = @"
    SELECT 
        u.id, u.username, u.created_at,
        s.work_duration, s.short_break_duration
    FROM users u
    LEFT JOIN user_settings s ON u.id = s.user_id
    WHERE u.id = @UserId";

var result = await connection.QueryAsync<User, UserSettings, User>(sql,
    (user, settings) => {
        user.Settings = settings;
        return user;
    },
    new { UserId = userId },
    splitOn: "work_duration"
);
```

### Agrégation (statistiques)

```sql
-- Statistiques journalières
SELECT 
    CAST(start_time AS DATE) AS SessionDate,
    session_type AS SessionType,
    COUNT(*) AS TotalSessions,
    SUM(CASE WHEN completed = 1 THEN 1 ELSE 0 END) AS CompletedSessions,
    SUM(duration_minutes) AS TotalMinutes
FROM pomodoro_sessions
WHERE user_id = @UserId
  AND start_time >= @StartDate
  AND start_time < @EndDate
GROUP BY CAST(start_time AS DATE), session_type
ORDER BY SessionDate DESC, session_type;
```

### Pagination

```sql
-- Récupérer sessions avec pagination
SELECT 
    id,
    session_type,
    duration_minutes,
    start_time,
    completed
FROM pomodoro_sessions
WHERE user_id = @UserId
ORDER BY start_time DESC
OFFSET @Offset ROWS
FETCH NEXT @PageSize ROWS ONLY;

-- Compter total pour pagination
SELECT COUNT(*) FROM pomodoro_sessions WHERE user_id = @UserId;
```

**Utilisation Dapper** :
```csharp
var offset = (page - 1) * pageSize;

const string sql = @"
    SELECT id, session_type, start_time, completed
    FROM pomodoro_sessions
    WHERE user_id = @UserId
    ORDER BY start_time DESC
    OFFSET @Offset ROWS
    FETCH NEXT @PageSize ROWS ONLY";

var sessions = await connection.QueryAsync<Session>(sql, new
{
    UserId = userId,
    Offset = offset,
    PageSize = pageSize
});
```

---

## Indexes et Performance

### Stratégie d'Indexation

```sql
-- ✅ Index sur colonnes fréquemment recherchées
CREATE INDEX idx_users_username ON users(username);

-- ✅ Index composé pour requêtes spécifiques
CREATE INDEX idx_sessions_user_start ON pomodoro_sessions(user_id, start_time DESC);

-- ✅ Index filtré (uniquement lignes pertinentes)
CREATE INDEX idx_sessions_completed ON pomodoro_sessions(completed, user_id)
WHERE completed = 1;

-- ✅ Index UNIQUE pour contraintes
CREATE UNIQUE INDEX idx_settings_user ON user_settings(user_id);
```

### Analyze Query Performance

```sql
-- Activer statistiques
SET STATISTICS TIME ON;
SET STATISTICS IO ON;

-- Votre requête
SELECT * FROM pomodoro_sessions WHERE user_id = @UserId;

-- Voir plan d'exécution
SET SHOWPLAN_XML ON;
GO
```

---

## Transactions avec Dapper

### Transaction Simple

```csharp
using var connection = new SqlConnection(connectionString);
connection.Open();
using var transaction = connection.BeginTransaction();

try
{
    // Opération 1
    await connection.ExecuteAsync(sql1, params1, transaction);
    
    // Opération 2
    await connection.ExecuteAsync(sql2, params2, transaction);
    
    // Commit si tout OK
    transaction.Commit();
}
catch
{
    // Rollback si erreur
    transaction.Rollback();
    throw;
}
```

### Transaction DELETE User (cascade)

```csharp
using var transaction = _connection.BeginTransaction();

try
{
    // 1. Supprimer sessions
    await _connection.ExecuteAsync(
        "DELETE FROM pomodoro_sessions WHERE user_id = @UserId",
        new { UserId = userId },
        transaction);

    // 2. Supprimer settings
    await _connection.ExecuteAsync(
        "DELETE FROM user_settings WHERE user_id = @UserId",
        new { UserId = userId },
        transaction);

    // 3. Supprimer user
    var rowsAffected = await _connection.ExecuteAsync(
        "DELETE FROM users WHERE id = @UserId",
        new { UserId = userId },
        transaction);

    if (rowsAffected == 0)
        throw new Exception("User not found");

    transaction.Commit();
    return true;
}
catch
{
    transaction.Rollback();
    throw;
}
```

---

## Migrations et Versioning

### Structure Recommandée

```
sql/
├── tables/
│   ├── 01_users.sql
│   ├── 02_user_settings.sql
│   └── 03_pomodoro_sessions.sql
├── indexes/
│   └── 01_performance_indexes.sql
├── seed/
│   └── 01_default_data.sql
└── migrations/
    ├── 001_initial_schema.sql
    └── 002_add_session_notes.sql
```

### Script Migration Exemple

```sql
-- migrations/002_add_session_notes.sql

-- Vérifier si colonne existe déjà
IF NOT EXISTS (
    SELECT * FROM sys.columns 
    WHERE object_id = OBJECT_ID('pomodoro_sessions') 
    AND name = 'notes'
)
BEGIN
    ALTER TABLE pomodoro_sessions
    ADD notes NVARCHAR(500) NULL;

    PRINT 'Colonne notes ajoutée';
END
ELSE
BEGIN
    PRINT 'Colonne notes existe déjà';
END
GO
```

---

## Sécurité SQL

### Règles Critiques

```sql
-- ✅ TOUJOURS : Utiliser paramètres Dapper
-- Côté C#
const string sql = "SELECT * FROM users WHERE username = @Username";
await connection.QueryAsync<User>(sql, new { Username = username });

-- ❌ JAMAIS : Concatenation SQL (injection SQL)
var sql = $"SELECT * FROM users WHERE username = '{username}'";

-- ✅ TOUJOURS : Valider contraintes CHECK
CONSTRAINT chk_sessions_type CHECK (session_type IN ('work', 'shortBreak', 'longBreak'))

-- ✅ TOUJOURS : Chiffrer connexion
Server=myserver.database.windows.net;Database=mydb;User Id=myuser;Password=mypass;Encrypt=True;

-- ❌ JAMAIS : Stocker données sensibles en clair
-- PINs doivent être hashés avec BCrypt côté application
```

### Permissions Utilisateur

```sql
-- Créer utilisateur app (principe du moindre privilège)
CREATE USER pomodoro_app WITH PASSWORD = 'StrongPassword123!';

-- Donner uniquement permissions nécessaires
GRANT SELECT, INSERT, UPDATE, DELETE ON users TO pomodoro_app;
GRANT SELECT, INSERT, UPDATE, DELETE ON user_settings TO pomodoro_app;
GRANT SELECT, INSERT, UPDATE, DELETE ON pomodoro_sessions TO pomodoro_app;

-- Pas de DROP, ALTER, TRUNCATE
```

---

## Bonnes Pratiques SQL Server

### Types de Données

```sql
-- ✅ BON : Types appropriés
username NVARCHAR(50)           -- Unicode, 50 chars max
pin_hash NVARCHAR(255)          -- BCrypt hash
duration_minutes INT            -- Entier suffisant
created_at DATETIME2            -- Précision 100ns, timezone-aware
completed BIT                   -- Boolean (0/1)

-- ❌ MAUVAIS : Types inappropriés
username VARCHAR(MAX)           -- Pas Unicode, trop large
duration_minutes DECIMAL(10,2)  -- Over-engineered
created_at DATETIME             -- Moins précis que DATETIME2
```

### Defaults et Constraints

```sql
-- ✅ BON : Valeurs par défaut intelligentes
created_at DATETIME2 DEFAULT SYSDATETIME()
completed BIT DEFAULT 0
work_duration INT DEFAULT 25

-- ✅ BON : Contraintes explicites
CONSTRAINT chk_sessions_duration CHECK (duration_minutes BETWEEN 1 AND 120)

-- ✅ BON : Foreign keys avec cascade
CONSTRAINT fk_sessions_user FOREIGN KEY (user_id) 
    REFERENCES users(id) ON DELETE CASCADE
```

---

## Commandes Utiles

```sql
-- Lister toutes les tables
SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_TYPE = 'BASE TABLE';

-- Lister colonnes d'une table
SELECT COLUMN_NAME, DATA_TYPE, IS_NULLABLE 
FROM INFORMATION_SCHEMA.COLUMNS 
WHERE TABLE_NAME = 'users';

-- Lister indexes
SELECT * FROM sys.indexes WHERE object_id = OBJECT_ID('pomodoro_sessions');

-- Taille de la base
EXEC sp_spaceused;

-- Statistiques table
EXEC sp_spaceused 'pomodoro_sessions';

-- Rebuilder indexes (maintenance)
ALTER INDEX ALL ON pomodoro_sessions REBUILD;

-- Mettre à jour statistiques
UPDATE STATISTICS pomodoro_sessions;
```

---

## Résumé des Règles SQL

1. **✅ TOUJOURS snake_case** - Tables et colonnes en snake_case
2. **✅ TOUJOURS timestamps** - `created_at` et `updated_at` sur toutes tables
3. **✅ TOUJOURS UTC** - Stocker dates en UTC (DATETIME2)
4. **✅ TOUJOURS paramètres Dapper** - Jamais de concatenation SQL
5. **✅ TOUJOURS CASCADE DELETE** - Foreign keys avec ON DELETE CASCADE
6. **✅ TOUJOURS contraintes CHECK** - Valider données au niveau DB
7. **✅ TOUJOURS indexes** - Sur colonnes de recherche/jointure
8. **✅ TOUJOURS NVARCHAR** - Pour support Unicode complet
9. **❌ JAMAIS SELECT *** - Sélectionner uniquement colonnes nécessaires
10. **❌ JAMAIS données sensibles en clair** - Hasher côté application
