namespace AskDelphi.Content.API.Exceptions;

[Serializable]
public class AskDelphiAPIFailedException : Exception
{
    public ErrorDetail? ErrorDetail { get; private set; }

    /// <summary>
    /// 
    /// </summary>
    public AskDelphiAPIFailedException()
    {
    }

    public AskDelphiAPIFailedException(string? message) : base(message)
    {
    }

    public AskDelphiAPIFailedException(string message, ErrorDetail errorDetail): base(message)
    {
        this.ErrorDetail = errorDetail;
    }

    public AskDelphiAPIFailedException(string? message, Exception? innerException) : base(message, innerException)
    {
    }
}