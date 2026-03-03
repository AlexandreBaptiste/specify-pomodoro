# C# Development Instructions - Pomodoro Timer Backend

Instructions spécifiques pour le développement backend en C# avec ASP.NET Core 9.

---

## Stack Technique

- **.NET Version** : 9.0
- **Framework** : ASP.NET Core Web API
- **ORM** : **Dapper uniquement** (pas d'Entity Framework)
- **Base de données** : SQL Server (Azure SQL ou local)
- **Authentification** : JWT Bearer avec BCrypt pour hashing PIN
- **Packages clés** :
  - `Dapper` (2.1.35+)
  - `BCrypt.Net-Next` (4.0.3+)
  - `Microsoft.AspNetCore.Authentication.JwtBearer`
  - `System.Data.SqlClient` ou `Microsoft.Data.SqlClient`

---

## Conventions de Nommage

### Classes et Types
```csharp
// Classes : PascalCase
public class PomodoroSession { }
public class UserSettings { }

// Interfaces : préfixe I
public interface ISessionService { }
public interface IAuthService { }

// Records pour DTOs
public record LoginRequest(string Username, string Pin);
public record SessionResponse(int Id, Guid UserId, DateTime StartTime);

// Enums : PascalCase
public enum SessionType
{
    Work,
    ShortBreak,
    LongBreak
}
```

### Méthodes et Variables
```csharp
// Méthodes : PascalCase avec verbes
public async Task<User> GetUserByUsernameAsync(string username)
public async Task<bool> ValidatePinAsync(string pin, string hashedPin)

// Paramètres et variables locales : camelCase
public async Task CreateSessionAsync(SessionRequest request, Guid userId)
{
    var sessionId = await _repository.InsertAsync(request);
    var startTime = DateTime.UtcNow;
}

// Propriétés : PascalCase
public string Username { get; set; }
public Guid UserId { get; set; }

// Constantes et champs privés : PascalCase
private const int TokenExpirationDays = 30;
private readonly IDbConnection _connection;
```

---

## Architecture et Patterns

### Structure des Dossiers
```
backend/PomodoroTimer.Api/
├── Controllers/          # Endpoints API
├── Services/            # Logique métier
├── Interfaces/          # Contrats des services
├── Models/              # Entités de domaine
├── BusinessObjects/     # DTOs et modèles de réponse
├── Requests/            # DTOs de requêtes
├── Responses/           # DTOs de réponses
├── Data/                # DbContext (configuration Dapper)
└── Program.cs           # Configuration et démarrage
```

### Pattern d'Architecture

#### 🚫 INTERDIT : Pattern Repository
```csharp
// ❌ NE PAS CRÉER DE REPOSITORY PATTERN
// Ce projet utilise Dapper directement dans les services

// ❌ MAUVAIS
public interface IUserRepository
{
    Task<User> GetByIdAsync(Guid userId);
}

public class UserRepository : IUserRepository
{
    // Ne pas créer cette couche superflue
}
```

#### ✅ RECOMMANDÉ : Services avec Dapper Direct
```csharp
// ✅ BON : Service avec Dapper directement
public class AuthService : IAuthService
{
    private readonly IDbConnection _connection;
    private readonly IConfiguration _configuration;

    public AuthService(IDbConnection connection, IConfiguration configuration)
    {
        _connection = connection;
        _configuration = configuration;
    }

    public async Task<User?> GetUserByUsernameAsync(string username)
    {
        const string sql = @"
            SELECT id, username, pin_hash, created_at, updated_at
            FROM users
            WHERE username = @Username";

        return await _connection.QuerySingleOrDefaultAsync<User>(sql, new { Username = username });
    }

    public async Task<Guid> RegisterUserAsync(string username, string pin)
    {
        var userId = Guid.NewGuid();
        var pinHash = BCrypt.Net.BCrypt.HashPassword(pin, 12);

        const string sql = @"
            INSERT INTO users (id, username, pin_hash)
            VALUES (@Id, @Username, @PinHash)";

        await _connection.ExecuteAsync(sql, new { Id = userId, Username = username, PinHash = pinHash });
        return userId;
    }
}
```

### Injection de Dépendances (Program.cs)

```csharp
// Configuration de la connexion SQL Server
builder.Services.AddScoped<IDbConnection>(sp =>
    new SqlConnection(builder.Configuration.GetConnectionString("DefaultConnection")));

// Enregistrement des services
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ISessionService, SessionService>();
builder.Services.AddScoped<ISettingsService, SettingsService>();

// JWT Authentication
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["JwtSettings:Issuer"],
            ValidAudience = builder.Configuration["JwtSettings:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["JwtSettings:Secret"]!))
        };
    });
```

---

## Requêtes Dapper

### Bonnes Pratiques

#### SELECT avec Mapping Automatique
```csharp
// ✅ Dapper mappe automatiquement colonnes vers propriétés
public async Task<IEnumerable<PomodoroSession>> GetUserSessionsAsync(Guid userId)
{
    const string sql = @"
        SELECT 
            id AS Id,
            user_id AS UserId,
            session_type AS SessionType,
            duration_minutes AS DurationMinutes,
            start_time AS StartTime,
            end_time AS EndTime,
            completed AS Completed
        FROM pomodoro_sessions
        WHERE user_id = @UserId
        ORDER BY start_time DESC";

    return await _connection.QueryAsync<PomodoroSession>(sql, new { UserId = userId });
}
```

#### INSERT avec Retour d'ID
```csharp
// SQL Server IDENTITY
public async Task<int> CreateSessionAsync(SessionRequest request, Guid userId)
{
    const string sql = @"
        INSERT INTO pomodoro_sessions (user_id, session_type, duration_minutes, start_time)
        OUTPUT INSERTED.id
        VALUES (@UserId, @SessionType, @DurationMinutes, @StartTime)";

    return await _connection.ExecuteScalarAsync<int>(sql, new
    {
        UserId = userId,
        SessionType = request.SessionType,
        DurationMinutes = request.DurationMinutes,
        StartTime = DateTime.UtcNow
    });
}
```

#### UPDATE avec Vérification
```csharp
public async Task<bool> UpdateSessionAsync(int sessionId, Guid userId, bool completed)
{
    const string sql = @"
        UPDATE pomodoro_sessions
        SET 
            completed = @Completed,
            end_time = CASE WHEN @Completed = 1 THEN SYSDATETIME() ELSE end_time END,
            updated_at = SYSDATETIME()
        WHERE id = @SessionId AND user_id = @UserId";

    var rowsAffected = await _connection.ExecuteAsync(sql, new
    {
        SessionId = sessionId,
        UserId = userId,
        Completed = completed
    });

    return rowsAffected > 0;
}
```

#### DELETE avec Cascade
```csharp
public async Task<bool> DeleteUserAsync(Guid userId)
{
    // Transactions avec Dapper
    using var transaction = _connection.BeginTransaction();
    try
    {
        // Supprimer sessions d'abord (foreign key)
        await _connection.ExecuteAsync(
            "DELETE FROM pomodoro_sessions WHERE user_id = @UserId",
            new { UserId = userId },
            transaction);

        // Supprimer settings
        await _connection.ExecuteAsync(
            "DELETE FROM user_settings WHERE user_id = @UserId",
            new { UserId = userId },
            transaction);

        // Supprimer user
        var rowsAffected = await _connection.ExecuteAsync(
            "DELETE FROM users WHERE id = @UserId",
            new { UserId = userId },
            transaction);

        transaction.Commit();
        return rowsAffected > 0;
    }
    catch
    {
        transaction.Rollback();
        throw;
    }
}
```

### 🚫 Anti-Patterns à Éviter

```csharp
// ❌ MAUVAIS : SELECT * (sélectionner toutes colonnes)
const string sql = "SELECT * FROM users";

// ✅ BON : Sélectionner uniquement colonnes nécessaires
const string sql = "SELECT id, username, created_at FROM users";

// ❌ MAUVAIS : Concatenation SQL (risque injection)
var sql = $"SELECT * FROM users WHERE username = '{username}'";

// ✅ BON : Paramètres Dapper (protection injection)
const string sql = "SELECT * FROM users WHERE username = @Username";
var user = await _connection.QuerySingleOrDefaultAsync<User>(sql, new { Username = username });

// ❌ MAUVAIS : Méthode synchrone (bloque thread)
var users = _connection.Query<User>(sql).ToList();

// ✅ BON : Méthode async (non-bloquant)
var users = await _connection.QueryAsync<User>(sql);
```

---

## Controllers et Endpoints

### Structure Standard

```csharp
[ApiController]
[Route("api/[controller]")]
public class SessionsController : ControllerBase
{
    private readonly ISessionService _sessionService;
    private readonly ILogger<SessionsController> _logger;

    public SessionsController(ISessionService sessionService, ILogger<SessionsController> logger)
    {
        _sessionService = sessionService;
        _logger = logger;
    }

    // GET api/sessions
    [HttpGet]
    [Authorize]
    public async Task<ActionResult<IEnumerable<SessionResponse>>> GetUserSessions()
    {
        var userId = GetUserIdFromToken();
        var sessions = await _sessionService.GetUserSessionsAsync(userId);
        return Ok(sessions);
    }

    // POST api/sessions
    [HttpPost]
    [Authorize]
    public async Task<ActionResult<SessionResponse>> CreateSession([FromBody] SessionRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var userId = GetUserIdFromToken();
        var session = await _sessionService.CreateSessionAsync(request, userId);
        return CreatedAtAction(nameof(GetSession), new { id = session.Id }, session);
    }

    // Helper: Extraire userId du JWT
    private Guid GetUserIdFromToken()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return Guid.Parse(userIdClaim!);
    }
}
```

### Gestion des Erreurs
```csharp
[HttpPost("login")]
public async Task<ActionResult<AuthResponse>> Login([FromBody] LoginRequest request)
{
    try
    {
        // Validation manuelle si nécessaire
        if (string.IsNullOrWhiteSpace(request.Username))
            return BadRequest(new { message = "Le nom d'utilisateur est requis" });

        if (!Regex.IsMatch(request.Pin, @"^\d{6}$"))
            return BadRequest(new { message = "Le PIN doit contenir exactement 6 chiffres" });

        var response = await _authService.LoginAsync(request);

        if (response == null)
            return Unauthorized(new { message = "Nom d'utilisateur ou PIN incorrect" });

        return Ok(response);
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Erreur lors de la connexion pour {Username}", request.Username);
        return StatusCode(500, new { message = "Une erreur s'est produite lors de la connexion" });
    }
}
```

---

## Sécurité

### PIN à 6 Chiffres avec BCrypt

```csharp
public class AuthService : IAuthService
{
    // Enregistrement : Hash du PIN
    public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
    {
        // Validation PIN (6 chiffres exactement)
        if (!Regex.IsMatch(request.Pin, @"^\d{6}$"))
            throw new ArgumentException("Le PIN doit contenir exactement 6 chiffres");

        // Hash avec BCrypt (12 rounds minimum)
        var pinHash = BCrypt.Net.BCrypt.HashPassword(request.Pin, 12);

        // Insérer user avec PIN hashé
        var userId = Guid.NewGuid();
        const string sql = @"
            INSERT INTO users (id, username, pin_hash)
            VALUES (@Id, @Username, @PinHash)";

        await _connection.ExecuteAsync(sql, new
        {
            Id = userId,
            Username = request.Username,
            PinHash = pinHash
        });

        // Générer JWT
        var token = GenerateJwtToken(userId, request.Username);
        return new AuthResponse(token, userId, request.Username);
    }

    // Connexion : Vérification PIN
    public async Task<AuthResponse?> LoginAsync(LoginRequest request)
    {
        // Récupérer user
        const string sql = "SELECT id, username, pin_hash FROM users WHERE username = @Username";
        var user = await _connection.QuerySingleOrDefaultAsync<User>(sql, new { Username = request.Username });

        if (user == null)
            return null;

        // Vérifier PIN avec BCrypt
        if (!BCrypt.Net.BCrypt.Verify(request.Pin, user.PinHash))
            return null;

        // Générer JWT
        var token = GenerateJwtToken(user.Id, user.Username);
        return new AuthResponse(token, user.Id, user.Username);
    }
}
```

### Génération JWT
```csharp
private string GenerateJwtToken(Guid userId, string username)
{
    var jwtSettings = _configuration.GetSection("JwtSettings");
    var secretKey = Encoding.UTF8.GetBytes(jwtSettings["Secret"]!);
    var expirationDays = int.Parse(jwtSettings["ExpirationDays"] ?? "30");

    var tokenDescriptor = new SecurityTokenDescriptor
    {
        Subject = new ClaimsIdentity(new[]
        {
            new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
            new Claim(ClaimTypes.Name, username),
            new Claim(JwtRegisteredClaimNames.Sub, username),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        }),
        Expires = DateTime.UtcNow.AddDays(expirationDays),
        Issuer = jwtSettings["Issuer"],
        Audience = jwtSettings["Audience"],
        SigningCredentials = new SigningCredentials(
            new SymmetricSecurityKey(secretKey),
            SecurityAlgorithms.HmacSha256Signature)
    };

    var tokenHandler = new JwtSecurityTokenHandler();
    var token = tokenHandler.CreateToken(tokenDescriptor);
    return tokenHandler.WriteToken(token);
}
```

### Configuration appsettings.json
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=PomodoroDb;Trusted_Connection=True;Encrypt=True;TrustServerCertificate=True;"
  },
  "JwtSettings": {
    "Secret": "VotreClefSecreteTresLongueEtSecurisee256BitsMinimum!",
    "Issuer": "PomodoroTimer.Api",
    "Audience": "PomodoroTimer.Frontend",
    "ExpirationDays": 30
  },
  "AllowedOrigins": [
    "http://localhost:5000",
    "https://pomodoro-frontend.azurestaticapps.net"
  ]
}
```

---

## Tests

### xUnit + Moq + FluentAssertions

```csharp
public class AuthServiceTests
{
    private readonly Mock<IDbConnection> _mockConnection;
    private readonly Mock<IConfiguration> _mockConfiguration;
    private readonly AuthService _authService;

    public AuthServiceTests()
    {
        _mockConnection = new Mock<IDbConnection>();
        _mockConfiguration = new Mock<IConfiguration>();
        
        // Configuration JWT pour tests
        var jwtSettings = new Dictionary<string, string>
        {
            ["JwtSettings:Secret"] = "TestSecretKeyMinimum256BitsForHmacSha256Algorithm!",
            ["JwtSettings:Issuer"] = "TestIssuer",
            ["JwtSettings:Audience"] = "TestAudience",
            ["JwtSettings:ExpirationDays"] = "30"
        };
        
        _mockConfiguration.Setup(c => c.GetSection("JwtSettings"))
            .Returns(new ConfigurationBuilder().AddInMemoryCollection(jwtSettings).Build().GetSection("JwtSettings"));

        _authService = new AuthService(_mockConnection.Object, _mockConfiguration.Object);
    }

    [Fact]
    public async Task RegisterAsync_Should_HashPin_And_CreateUser()
    {
        // Arrange
        var request = new RegisterRequest("testuser", "123456");
        _mockConnection.Setup(c => c.ExecuteAsync(It.IsAny<string>(), It.IsAny<object>(), null, null, null))
            .ReturnsAsync(1);

        // Act
        var result = await _authService.RegisterAsync(request);

        // Assert
        result.Should().NotBeNull();
        result.Username.Should().Be("testuser");
        result.Token.Should().NotBeNullOrEmpty();
        _mockConnection.Verify(c => c.ExecuteAsync(
            It.Is<string>(sql => sql.Contains("INSERT INTO users")),
            It.Is<object>(p => ((dynamic)p).Username == "testuser"),
            null, null, null), Times.Once);
    }

    [Theory]
    [InlineData("12345")]     // 5 chiffres
    [InlineData("1234567")]   // 7 chiffres
    [InlineData("12345a")]    // Contient lettre
    [InlineData("")]          // Vide
    public async Task RegisterAsync_Should_ThrowException_When_InvalidPinFormat(string invalidPin)
    {
        // Arrange
        var request = new RegisterRequest("testuser", invalidPin);

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _authService.RegisterAsync(request));
    }

    [Fact]
    public async Task LoginAsync_Should_ReturnNull_When_InvalidCredentials()
    {
        // Arrange
        var request = new LoginRequest("testuser", "654321");
        _mockConnection.Setup(c => c.QuerySingleOrDefaultAsync<User>(
            It.IsAny<string>(), It.IsAny<object>(), null, null, null))
            .ReturnsAsync((User?)null);

        // Act
        var result = await _authService.LoginAsync(request);

        // Assert
        result.Should().BeNull();
    }
}
```

---

## Performance

### Async/Await Obligatoire
```csharp
// ✅ BON : Toutes requêtes async
public async Task<User?> GetUserAsync(Guid userId)
{
    const string sql = "SELECT * FROM users WHERE id = @UserId";
    return await _connection.QuerySingleOrDefaultAsync<User>(sql, new { UserId = userId });
}

// ❌ MAUVAIS : Méthode synchrone bloquante
public User? GetUser(Guid userId)
{
    const string sql = "SELECT * FROM users WHERE id = @UserId";
    return _connection.QuerySingleOrDefault<User>(sql, new { UserId = userId });
}
```

### Caching avec IMemoryCache
```csharp
public class SettingsService : ISettingsService
{
    private readonly IDbConnection _connection;
    private readonly IMemoryCache _cache;

    public async Task<UserSettings?> GetUserSettingsAsync(Guid userId)
    {
        var cacheKey = $"settings_{userId}";

        // Vérifier cache
        if (_cache.TryGetValue(cacheKey, out UserSettings? cachedSettings))
            return cachedSettings;

        // Query DB si pas en cache
        const string sql = "SELECT * FROM user_settings WHERE user_id = @UserId";
        var settings = await _connection.QuerySingleOrDefaultAsync<UserSettings>(sql, new { UserId = userId });

        // Mettre en cache (5 minutes)
        if (settings != null)
        {
            _cache.Set(cacheKey, settings, TimeSpan.FromMinutes(5));
        }

        return settings;
    }

    public async Task UpdateUserSettingsAsync(Guid userId, SettingsRequest request)
    {
        // Update DB
        const string sql = @"
            UPDATE user_settings
            SET work_duration = @WorkDuration, short_break_duration = @ShortBreakDuration
            WHERE user_id = @UserId";
        
        await _connection.ExecuteAsync(sql, new
        {
            UserId = userId,
            WorkDuration = request.WorkDuration,
            ShortBreakDuration = request.ShortBreakDuration
        });

        // Invalider cache
        _cache.Remove($"settings_{userId}");
    }
}
```

---

## Debugging et Logging

### ILogger Structuré
```csharp
public class SessionService : ISessionService
{
    private readonly ILogger<SessionService> _logger;

    public async Task<SessionResponse> CreateSessionAsync(SessionRequest request, Guid userId)
    {
        _logger.LogInformation(
            "Création session pour user {UserId} : type={SessionType}, durée={Duration}min",
            userId, request.SessionType, request.DurationMinutes);

        try
        {
            var sessionId = await InsertSessionAsync(request, userId);
            
            _logger.LogInformation("Session {SessionId} créée avec succès", sessionId);
            return new SessionResponse(sessionId, userId, DateTime.UtcNow);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur création session pour user {UserId}", userId);
            throw;
        }
    }
}
```

---

## Commandes Utiles

```bash
# Build
dotnet build

# Run
dotnet run --project backend/PomodoroTimer.Api

# Tests
dotnet test

# Watch mode (auto-reload)
dotnet watch run --project backend/PomodoroTimer.Api

# Publier
dotnet publish -c Release -o ./publish

# Vérifier packages vulnérables
dotnet list package --vulnerable

# Mettre à jour packages
dotnet add package Dapper --version 2.1.35
```

---

## Résumé des Règles Critiques

1. **❌ JAMAIS Entity Framework** - Utiliser Dapper uniquement
2. **❌ JAMAIS Repository Pattern** - Services avec Dapper direct
3. **✅ TOUJOURS async/await** - Jamais de méthodes synchrones bloquantes
4. **✅ TOUJOURS paramètres Dapper** - Protection contre injection SQL
5. **✅ TOUJOURS hashage BCrypt** - Jamais PIN en clair (12 rounds min)
6. **✅ TOUJOURS validation PIN** - Regex `^\d{6}$` frontend ET backend
7. **✅ TOUJOURS JWT sécurisé** - 256+ bits, expiration 30 jours
8. **✅ TOUJOURS logging structuré** - ILogger avec paramètres typés
