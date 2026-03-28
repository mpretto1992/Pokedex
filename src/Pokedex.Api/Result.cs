namespace Pokedex.Api;

public sealed class Result<TSuccess>
{
    public TSuccess Success { get; }
    
    public string Error { get; }
    
    public bool IsSuccessful => string.IsNullOrEmpty(Error);

    public bool IsAnException { get; }

    private Result(TSuccess success, string error = null,  bool isAnException = false)
    {
        Success = success;
        Error = error;
        IsAnException = isAnException;
    }

    public static Result<TSuccess> CreateSuccess(TSuccess success)
    {
        return new Result<TSuccess>(success);
    }

    public static Result<TSuccess> CreateError(string error, bool isAnException = false)
    {
        return new Result<TSuccess>(default, error, isAnException);
    }
}