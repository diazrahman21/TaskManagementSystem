namespace TaskManagement.Application.Common.Models;

/// <summary>
/// Pembungkus hasil operasi tanpa exception untuk skenario yang tidak luar biasa.
/// Service utama menggunakan exception (NotFound/Conflict/Validation) yang dipetakan
/// oleh middleware, namun <see cref="Result"/> tersedia untuk pemakaian lain.
/// </summary>
public class Result
{
    protected Result(bool isSuccess, string? error)
    {
        if (isSuccess && error is not null)
        {
            throw new InvalidOperationException("Result sukses tidak boleh memiliki error.");
        }

        IsSuccess = isSuccess;
        Error = error;
    }

    public bool IsSuccess { get; }

    public bool IsFailure => !IsSuccess;

    public string? Error { get; }

    public static Result Success() => new(true, null);

    public static Result Failure(string error) => new(false, error);

    public static Result<T> Success<T>(T value) => new(value, true, null);

    public static Result<T> Failure<T>(string error) => new(default, false, error);
}

/// <summary>
/// Pembungkus hasil operasi yang membawa nilai.
/// </summary>
public class Result<T> : Result
{
    internal Result(T? value, bool isSuccess, string? error) : base(isSuccess, error)
    {
        Value = value;
    }

    public T? Value { get; }
}
