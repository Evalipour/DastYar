using App.EndPoint.UI.Exceptions;

public class UnauthorizedException : AppException
{

    public UnauthorizedException(string message) : base(message, 401)
    {
    }
}


