using PaStudy.Core.Helpers.Exceptions;
using PaStudy.Core.Helpers.Exceptions.AssignmentExceptions;
using PaStudy.Core.Interfaces.Repository;
using PaStudy.Core.Interfaces.Service;

namespace PaStudy.Core.Services;

public class CourseAccessService : ICourseAccessService
{
    private readonly ICourseRepository _courseRepository;
    private readonly ITeacherRepository _teacherRepository;
    private readonly IEnrollmentRepository _enrollmentRepository;

    public CourseAccessService(
        ICourseRepository courseRepository,
        ITeacherRepository teacherRepository,
        IEnrollmentRepository enrollmentRepository)
    {
        _courseRepository = courseRepository;
        _teacherRepository = teacherRepository;
        _enrollmentRepository = enrollmentRepository;
    }

    public async Task EnsureTeachesAsync(string userId, int courseId, CancellationToken ct = default)
    {
        if (await _teacherRepository.TeachesCourseAsync(userId, courseId, ct))
            return;

        if (!await _courseRepository.ExistsAsync(courseId, ct))
            throw new NotFoundException("Курс не знайдено.");

        throw new ForbiddenException("Ви не викладаєте на цьому курсі.");
    }

    public async Task EnsureEnrolledAsync(string userId, int courseId, CancellationToken ct = default)
    {
        if (!await _enrollmentRepository.IsEnrolledAsync(userId, courseId, ct))
            throw new NotEnrolledException("Ви не записані на цей курс.");
    }

    public async Task EnsureMemberAsync(string userId, int courseId, CancellationToken ct = default)
    {
        if (await _teacherRepository.TeachesCourseAsync(userId, courseId, ct))
            return;

        await EnsureEnrolledAsync(userId, courseId, ct);
    }
}
