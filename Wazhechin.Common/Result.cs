namespace Wazhechin.Common;

public class Result(bool isSuccess, string message)
{
    public bool IsSuccess { get; private set; } = isSuccess;
    public string Message { get; private set; } = message;

    public static Result Success(string message = "") => new(true, message);
    public static Result Failure(string message = "") => new(false, message);
}
public class Result<T> : Result
{
    public T? Value { get; private set; }

    private Result(bool isSuccess, string message, T? value) : base(isSuccess, message)
    {
        Value = value;
    }

    public static Result<T> Success(T value, string message = "") =>
        new(true, message, value);

    public new static Result<T> Failure(string message = "") =>
        new(false, message, default);
}