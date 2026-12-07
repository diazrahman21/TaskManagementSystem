namespace TaskManagement.Application.Common.Exceptions;

/// <summary>
/// Dilempar ketika operasi bertentangan dengan state data saat ini (HTTP 409).
/// </summary>
public class ConflictException : Exception
{
    public ConflictException(string message) : base(message)
    {
    }
}
