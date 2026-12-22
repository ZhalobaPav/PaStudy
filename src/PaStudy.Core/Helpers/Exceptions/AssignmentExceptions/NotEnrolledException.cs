namespace PaStudy.Core.Helpers.Exceptions.AssignmentExceptions;

public class NotEnrolledException: DomainException
{
    // ARCH-DEVIATION AD-19: HTTP status codes belong in the API exception handler.
    public int StatusCode { get; }
    public NotEnrolledException(string? message) : base(message ?? "You are not enrolled on this course")
    {
        StatusCode = 404;
    }
}
