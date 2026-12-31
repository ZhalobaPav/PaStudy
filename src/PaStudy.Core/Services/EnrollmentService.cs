using PaStudy.Core.Helpers.DTOs.Enrollment;
using PaStudy.Core.Helpers.Exceptions;
using PaStudy.Core.Interfaces.Repository;
using PaStudy.Core.Interfaces.Service;

namespace PaStudy.Core.Services;

public class EnrollmentService : IEnrollmentService
{
    private readonly IEnrollmentRepository _enrollmentRepository;
    private readonly IStudentRepository _studentRepository;
    private readonly ICourseRepository _courseRepository;
    private readonly ICourseAccessService _courseAccess;

    public EnrollmentService(
        IEnrollmentRepository enrollmentRepository,
        IStudentRepository studentRepository,
        ICourseRepository courseRepository,
        ICourseAccessService courseAccess)
    {
        _enrollmentRepository = enrollmentRepository;
        _studentRepository = studentRepository;
        _courseRepository = courseRepository;
        _courseAccess = courseAccess;
    }

    public async Task EnrollAsync(int courseId, string userId, CancellationToken ct = default)
    {
        var student = await _studentRepository.GetByUserIdAsync(userId, ct)
            ?? throw new ForbiddenException("Записатися на курс може лише студент.");

        if (!await _courseRepository.ExistsAsync(courseId, ct))
            throw new NotFoundException("Курс не знайдено.");

        if (await _enrollmentRepository.IsEnrolledAsync(userId, courseId, ct))
            return;

        await _enrollmentRepository.AddAsync(courseId, new[] { student.Id }, userId, ct);
    }

    public async Task<BulkEnrollmentResult> BulkEnrollAsync(int courseId, List<string> emails, string userId, CancellationToken ct = default)
    {
        if (emails == null || emails.Count == 0)
            throw new BadRequestException("Список імейлів не може бути порожнім.");

        await _courseAccess.EnsureTeachesAsync(userId, courseId, ct);

        var studentIds = await _studentRepository.GetIdsByEmailsAsync(emails, ct);
        if (studentIds.Count == 0)
            return new BulkEnrollmentResult { Message = "Не знайдено жодного студента з вказаними імейлами." };

        var alreadyEnrolled = await _enrollmentRepository.GetEnrolledStudentIdsAsync(courseId, studentIds, ct);
        var newStudentIds = studentIds.Except(alreadyEnrolled).ToList();

        if (newStudentIds.Count > 0)
            await _enrollmentRepository.AddAsync(courseId, newStudentIds, userId, ct);

        var skipped = studentIds.Count - newStudentIds.Count;
        return new BulkEnrollmentResult
        {
            Success = true,
            EnrolledCount = newStudentIds.Count,
            SkippedCount = skipped,
            Message = $"Успішно зараховано: {newStudentIds.Count}. Пропущено (вже були на курсі): {skipped}."
        };
    }

    public async Task<List<TeacherGradebookDto>> GetGradebookAsync(int courseId, string userId, CancellationToken ct = default)
    {
        await _courseAccess.EnsureTeachesAsync(userId, courseId, ct);
        return await _enrollmentRepository.GetCourseGradebookAsync(courseId, ct);
    }
}
