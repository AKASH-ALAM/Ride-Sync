namespace RideSync.Application.Common;

/// <summary>
/// The result envelope handlers return instead of throwing for expected failures.
/// Single responsibility: carry (Outcome, Value, Error) from Application back to the caller.
/// Services/handlers never touch HTTP — the controller decides how to show the outcome (MVC separation).
/// </summary>
public record Result<T>(Outcome Outcome, T? Value = default, string? Error = null)
{
    public bool Ok => Outcome == Outcome.Ok;
    public static Result<T> Success(T v) => new(Outcome.Ok, v);
    public static Result<T> Fail(Outcome o, string msg) => new(o, default, msg);
}
