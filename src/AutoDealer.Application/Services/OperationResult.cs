namespace AutoDealer.Application;

public class OperationResult
{
    public bool IsSuccess { get; }
    public string Message { get; }

    protected OperationResult(bool isSuccess, string message)
    {
        IsSuccess = isSuccess;
        Message = message;
    }

    public static OperationResult Success(string message) => new(true, message);
    public static OperationResult Failure(string message) => new(false, message);
}

public sealed class OperationResult<T> : OperationResult
{
    public T Value { get; }

    private OperationResult(bool isSuccess, string message, T value)
        : base(isSuccess, message)
    {
        Value = value;
    }

    public static new OperationResult<T> Success(T value, string message) => new(true, message, value);
    public static new OperationResult<T> Failure(string message) => new(false, message, default!);
}