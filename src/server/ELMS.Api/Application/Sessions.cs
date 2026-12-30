namespace Elms.Application;

public record Credentials(string? UserName, string? Password)
{
    public bool Valid => !string.IsNullOrWhiteSpace(UserName) && UserName.Length <= 256
        && !string.IsNullOrWhiteSpace(Password) && Password.Length <= 1024;
}
public record LoginResult(string AccessToken, DateTime ExpiresAtUtc);

public record PasswordInput(string? CurrentPassword, string? NewPassword, string? ConfirmPassword)
{
    public PasswordOutcome Validate()
    {
        if (string.IsNullOrWhiteSpace(CurrentPassword) || string.IsNullOrWhiteSpace(NewPassword)
            || string.IsNullOrWhiteSpace(ConfirmPassword)) return PasswordOutcome.Required;
        if (CurrentPassword.Length > 1024 || NewPassword.Length > 1024 || ConfirmPassword.Length > 1024)
            return PasswordOutcome.TooLong;
        if (NewPassword != ConfirmPassword) return PasswordOutcome.Mismatch;
        return NewPassword == CurrentPassword ? PasswordOutcome.Unchanged : PasswordOutcome.Valid;
    }
}

public enum PasswordOutcome { Valid, Required, TooLong, Mismatch, Unchanged, Invalid, Policy, InvalidSession, Conflict, Changed }

public sealed class ChangePassword(ISessions sessions)
{
    public Task<PasswordOutcome> Execute(PasswordInput body, string actor, string sessionId, string traceId,
        CancellationToken ct)
    {
        var validation = body.Validate();
        return validation != PasswordOutcome.Valid ? Task.FromResult(validation) :
            sessions.ChangePassword(actor, sessionId, body.CurrentPassword!, body.NewPassword!, traceId, ct);
    }
}

public interface ISessions
{
    Task<PasswordOutcome> ChangePassword(string userId, string sessionId, string current, string next, string traceId, CancellationToken ct);
    Task<(LoginResult? Result, string? UserId)> Login(Credentials input, string traceId, CancellationToken ct);
    Task<bool> IsActive(string? userId, string? sessionId, CancellationToken ct);
    Task<bool> Logout(string userId, Guid sessionId, string traceId, CancellationToken ct);
}

public interface IAudit
{
    Task Save(string action, int status, string traceId, string? userId, string resource, CancellationToken ct, Guid? id = null,
        AuditDetail? detail = null);
}

public record AuditDetail(Guid? BranchId, string? Summary, string? ChangesJson);
