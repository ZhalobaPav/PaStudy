namespace PaStudy.Core.Helpers.Exceptions;

public class ForbiddenException: DomainException
{
    // ARCH-DEVIATION AD-19: HTTP status codes belong in the API exception handler.
    public int StatusCode { get; }
    public ForbiddenException(string? message): base(message ?? "You do not have permission to perform this action.")
    {
        StatusCode = 403;
    }
}
