namespace HR4Us.api.ExceptionHandling;

/// <summary>
/// Custom exception for business logic errors.
/// </summary>
public class BusinessExceptions : Exception
{
    public BusinessExceptions(string message) : base(message) { }
}

/// <summary>
/// Custom exception for data access errors.
/// </summary>
public class DataAccessExceptions : Exception
{
    public DataAccessExceptions(string message, Exception InnerException) : base(message, InnerException) { }
}
