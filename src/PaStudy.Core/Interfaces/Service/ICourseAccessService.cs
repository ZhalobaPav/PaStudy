namespace PaStudy.Core.Interfaces.Service;

public interface ICourseAccessService
{
    /// <summary>Throws unless the user teaches the course.</summary>
    Task EnsureTeachesAsync(string userId, int courseId, CancellationToken ct = default);
    /// <summary>Throws unless the user is a student enrolled in the course.</summary>
    Task EnsureEnrolledAsync(string userId, int courseId, CancellationToken ct = default);
    /// <summary>Throws unless the user teaches the course or is enrolled in it.</summary>
    Task EnsureMemberAsync(string userId, int courseId, CancellationToken ct = default);
}
