using PomodoroTimer.Api.Requests;
using PomodoroTimer.Api.Responses;

namespace PomodoroTimer.Api.Interfaces;

public enum DeleteAccountResult
{
    Success,
    UserNotFound,
    InvalidPin
}

public interface IAuthService
{
    Task<AuthResponse?> RegisterAsync(RegisterRequest request);

    Task<AuthResponse?> LoginAsync(LoginRequest request);

    Task<DeleteAccountResult> DeleteAccountAsync(Guid userId, string pin);

    string GenerateJwtToken(Guid userId, string username);
}