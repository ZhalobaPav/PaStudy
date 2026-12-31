using PaStudy.Core.Helpers.DTOs.Assignment.Quiz;

namespace PaStudy.Core.Interfaces.Service;

public interface IQuizAttemptService
{
    Task<AttemptStartResponseDto> StartAsync(int quizId, string userId, CancellationToken ct = default);
    Task<AttemptStartResponseDto> GetForTeacherAsync(int attemptId, string userId, CancellationToken ct = default);
}
