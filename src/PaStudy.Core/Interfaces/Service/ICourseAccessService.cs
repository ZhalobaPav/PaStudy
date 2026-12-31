namespace PaStudy.Core.Interfaces.Service;

public interface ICourseAccessService
{
    Task EnsureTeachesAsync(string userId, int courseId, CancellationToken ct = default);
    Task EnsureEnrolledAsync(string userId, int courseId, CancellationToken ct = default);
    Task EnsureMemberAsync(string userId, int courseId, CancellationToken ct = default);
}
