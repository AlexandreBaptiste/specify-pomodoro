using PomodoroTimer.Api.Requests;
using PomodoroTimer.Api.Responses;

namespace PomodoroTimer.Api.Interfaces;

public interface ISessionService
{
    Task<int> RecordSessionAsync(Guid userId, SessionRequest request);
    Task<List<SessionResponse>> GetSessionsAsync(Guid userId, DateTime? startDate, DateTime? endDate, int? limit);

    /// <summary>
    /// Deletes a session owned by the specified user.
    /// </summary>
    /// <returns>True if the session was found and deleted; false otherwise.</returns>
    Task<bool> DeleteSessionAsync(Guid userId, int sessionId);
}
