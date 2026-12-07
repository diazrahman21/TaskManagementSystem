namespace TaskManagement.Application.Common.Exceptions;

/// <summary>
/// Dilempar ketika data yang diminta tidak ditemukan (HTTP 404).
/// </summary>
public class NotFoundException : Exception
{
    public NotFoundException(string message) : base(message)
    {
    }

    public NotFoundException(string resource, object key)
        : base($"{resource} dengan id '{key}' tidak ditemukan.")
    {
    }
}
