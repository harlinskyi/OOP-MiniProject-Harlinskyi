namespace AutoDealer.Application;

/// <summary>
/// Універсальний результат бізнес-операції без payload.
/// </summary>
public class OperationResult
{
    /// <summary>
    /// Ознака успішності виконання.
    /// </summary>
    public bool IsSuccess { get; }

    /// <summary>
    /// Людиночитне повідомлення про результат.
    /// </summary>
    public string Message { get; }

    protected OperationResult(bool isSuccess, string message)
    {
        IsSuccess = isSuccess;
        Message = message;
    }

    /// <summary>
    /// Створює успішний результат.
    /// </summary>
    public static OperationResult Success(string message) => new(true, message);

    /// <summary>
    /// Створює неуспішний результат.
    /// </summary>
    public static OperationResult Failure(string message) => new(false, message);
}

/// <summary>
/// Універсальний результат бізнес-операції з payload.
/// </summary>
public sealed class OperationResult<T> : OperationResult
{
    /// <summary>
    /// Корисні дані успішної операції.
    /// </summary>
    public T Value { get; }

    private OperationResult(bool isSuccess, string message, T value)
        : base(isSuccess, message)
    {
        Value = value;
    }

    /// <summary>
    /// Створює успішний результат з payload.
    /// </summary>
    public static OperationResult<T> Success(T value, string message) => new(true, message, value);

    /// <summary>
    /// Створює неуспішний результат.
    /// </summary>
    public static new OperationResult<T> Failure(string message) => new(false, message, default!);
}