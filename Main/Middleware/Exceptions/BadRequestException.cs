namespace Main.Middleware.Excepions;

public class BadRequestException : Exception
{
    public BadRequestException(string message) : base(message) { }
}