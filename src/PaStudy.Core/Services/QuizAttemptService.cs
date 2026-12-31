using PaStudy.Core.Helpers.DTOs.Assignment.Quiz;
using PaStudy.Core.Helpers.Exceptions;
using PaStudy.Core.Interfaces.Repository;
using PaStudy.Core.Interfaces.Service;

namespace PaStudy.Core.Services;

public class QuizAttemptService : IQuizAttemptService
{
    private readonly IQuizRepository _quizRepository;
    private readonly IAssignmentRepository _assignmentRepository;
    private readonly ICourseAccessService _courseAccess;

    public QuizAttemptService(
        IQuizRepository quizRepository,
        IAssignmentRepository assignmentRepository,
        ICourseAccessService courseAccess)
    {
        _quizRepository = quizRepository;
        _assignmentRepository = assignmentRepository;
        _courseAccess = courseAccess;
    }

    public async Task<AttemptStartResponseDto> StartAsync(int quizId, string userId, CancellationToken ct = default)
    {
        var courseId = await _assignmentRepository.GetCourseIdAsync(quizId, ct)
            ?? throw new NotFoundException("Квіз не знайдено.");

        await _courseAccess.EnsureEnrolledAsync(userId, courseId, ct);
        return await _quizRepository.StartAttemptAsync(quizId, userId);
    }

    public async Task<AttemptStartResponseDto> GetForTeacherAsync(int attemptId, string userId, CancellationToken ct = default)
    {
        var courseId = await _quizRepository.GetAttemptCourseIdAsync(attemptId, ct)
            ?? throw new NotFoundException("Спробу не знайдено.");

        await _courseAccess.EnsureTeachesAsync(userId, courseId, ct);
        return await _quizRepository.GetQuizAttemptDetailsAsync(attemptId);
    }
}
