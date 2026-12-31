using PaStudy.Core.Entities.Assignments;
using PaStudy.Core.Helpers.DTOs.Assignment.Quiz;

namespace PaStudy.Core.Interfaces.Repository;

public interface IQuizRepository
{
    Task<AttemptStartResponseDto> StartAttemptAsync(int quizId, string userId);
    Task<AttemptResultDto> SubmitAttemptAsync(int attemptId, string userId);
    Task SaveAnswerAsync(int attemptId, string userId, AttemptAnswerPatchDto dto);
    Task<int?> GetAttemptCourseIdAsync(int attemptId, CancellationToken ct = default);
    Task<AttemptStartResponseDto> GetQuizAttemptDetailsAsync(int attemptId);
}
