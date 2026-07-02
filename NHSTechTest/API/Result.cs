using API.Services;

namespace API;

public class Result
{
    public bool Success { get; }
    public ResultError Error { get; }
    public string ErrorMessage { get; }

    public Result(ResultError error, string errorMessage)
    {
        Success = false;
        Error = error;
        ErrorMessage = errorMessage;
    }

    public Result()
    {
        Success = true;
        Error = ResultError.None;
        ErrorMessage = string.Empty;
    }
}

public class Result<T> : Result
{
    public Result(T data)
    {
        Data = data;
    }
    
    public Result(ResultError error, string errorMessage) : base(error, errorMessage)
    {
    }

    public T? Data { get; }
}