using PaStudy.Core.Helpers.DTOs.Course;
using PaStudy.Core.Helpers.Exceptions;
using PaStudy.Core.Interfaces.Repository;
using PaStudy.Core.Interfaces.Service;

namespace PaStudy.Core.Services;

public class CourseService : ICourseService
{
    private readonly ICourseRepository _courseRepository;
    private readonly ITeacherRepository _teacherRepository;
    private readonly ICourseAccessService _courseAccess;

    public CourseService(
        ICourseRepository courseRepository,
        ITeacherRepository teacherRepository,
        ICourseAccessService courseAccess)
    {
        _courseRepository = courseRepository;
        _teacherRepository = teacherRepository;
        _courseAccess = courseAccess;
    }

    public async Task<CourseResponseDto> CreateAsync(CreateCourseDto dto, string userId, CancellationToken ct = default)
    {
        var (created, failed) = await CreateManyAsync([dto], userId, ct);
        return failed.Count == 0 ? created[0] : throw new NotFoundException(failed[0].Reason);
    }

    public async Task<BulkCreateCoursesResult> BulkCreateAsync(List<CreateCourseDto> dtos, string userId, CancellationToken ct = default)
    {
        if (dtos == null || dtos.Count == 0)
            throw new BadRequestException("Список курсів не може бути порожнім.");

        var (created, failed) = await CreateManyAsync(dtos, userId, ct);

        return new BulkCreateCoursesResult($"Створено курсів: {created.Count} з {dtos.Count}.", created, failed);
    }

    private async Task<(IReadOnlyList<CourseResponseDto> Created, IReadOnlyList<FailedCourseDto> Failed)> CreateManyAsync(
        IReadOnlyList<CreateCourseDto> dtos, string userId, CancellationToken ct)
    {
        // The caller must be a teacher even when the course is created for another teacher.
        var caller = await _teacherRepository.GetByUserIdAsync(userId, ct)
            ?? throw new ForbiddenException("Створювати курси можуть лише викладачі.");

        var items = dtos.Select(dto => (Course: dto, TeacherId: dto.TeacherId ?? caller.Id)).ToList();
        var otherTeacherIds = items.Select(item => item.TeacherId).Where(id => id != caller.Id).Distinct().ToList();
        var knownTeacherIds = otherTeacherIds.Count == 0
            ? []
            : await _teacherRepository.GetExistingIdsAsync(otherTeacherIds, ct);
        knownTeacherIds.Add(caller.Id);

        var valid = items.Where(item => knownTeacherIds.Contains(item.TeacherId)).ToList();
        var failed = items
            .Where(item => !knownTeacherIds.Contains(item.TeacherId))
            .Select(item => new FailedCourseDto(item.Course.Title, "Викладача не знайдено."))
            .ToList();

        var created = valid.Count == 0 ? [] : await _courseRepository.CreateAsync(valid, ct);
        return (created, failed);
    }

    public async Task UpdateAsync(UpdateCourseDto dto, string userId, CancellationToken ct = default)
    {
        await _courseAccess.EnsureTeachesAsync(userId, dto.Id, ct);
        await _courseRepository.UpdateAsync(dto, ct);
    }
}
