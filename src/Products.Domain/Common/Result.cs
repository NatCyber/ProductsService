namespace Products.Domain.Common;

public sealed class Result<T>
{
    public T? Value { get; }
    public bool IsSuccess { get; }
    public string? Error { get; }
    public int StatusCode { get; }

    private Result(T value)
    {
        Value = value;
        IsSuccess = true;
        Error = null;
        StatusCode = 200;
    }

    private Result(string error, int statusCode)
    {
        Value = default;
        IsSuccess = false;
        Error = error;
        StatusCode = statusCode;
    }

    public static Result<T> Success(T value) => new(value);
    public static Result<T> Failure(string error, int statusCode = 400) => new(error, statusCode);
}
