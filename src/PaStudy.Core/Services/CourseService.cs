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
        // The caller must be a teacher even when the course is created for another teacher.
        var teacher = await _teacherRepository.GetByUserIdAsync(userId, ct)
            ?? throw new ForbiddenException("Створювати курси можуть лише викладачі.");

        if (dto.TeacherId.HasValue && dto.TeacherId.Value != teacher.Id)
        {
            teacher = await _teacherRepository.GetByIdAsync(dto.TeacherId.Value, ct)
                ?? throw new NotFoundException("Викладача не знайдено.");
        }

        return await _courseRepository.CreateAsync(dto, teacher.Id, ct);
    }

    public async Task<BulkCreateCoursesResult> BulkCreateAsync(List<CreateCourseDto> dtos, string userId, CancellationToken ct = default)
    {
        if (dtos == null || dtos.Count == 0)
            throw new BadRequestException("Список курсів не може бути порожнім.");

        var created = new List<CourseResponseDto>();
        var failed = new List<FailedCourseDto>();

        foreach (var dto in dtos)
        {
            try
            {
                created.Add(await CreateAsync(dto, userId, ct));
            }
            catch (NotFoundException ex)
            {
                failed.Add(new FailedCourseDto(dto.Title, ex.Message));
            }
        }

        return new BulkCreateCoursesResult($"Створено курсів: {created.Count} з {dtos.Count}.", created, failed);
    }

    public async Task UpdateAsync(UpdateCourseDto dto, string userId, CancellationToken ct = default)
    {
        await _courseAccess.EnsureTeachesAsync(userId, dto.Id, ct);
        await _courseRepository.UpdateAsync(dto, ct);
    }
}
