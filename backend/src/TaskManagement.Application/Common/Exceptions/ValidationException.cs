namespace TaskManagement.Application.Common.Exceptions;

/// <summary>
/// Dilempar ketika validasi input gagal (HTTP 400).
/// </summary>
public class ValidationException : Exception
{
    public ValidationException(IDictionary<string, string[]> errors)
        : base("Satu atau lebih validasi gagal.")
    {
        Errors = errors;
    }

    public ValidationException(string propertyName, string error)
        : this(new Dictionary<string, string[]> { [propertyName] = new[] { error } })
    {
    }

    public IDictionary<string, string[]> Errors { get; }
}
