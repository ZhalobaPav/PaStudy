using System.Collections.Immutable;
using PaStudy.Core.Entities;
using PaStudy.Core.Helpers.DTOs.Student;
using PaStudy.Core.Helpers.FilterObjects.UserFilters;

namespace PaStudy.Core.Interfaces.Repository;

public interface IStudentRepository
{
    Task<ImmutableArray<StudentDto>> GetStudentsAsync(UserFilter userFilter, int skip, int take, CancellationToken cancellationToken);
    Task<int> CountStudentsAsync(UserFilter userFilter, CancellationToken ct);
    Task<Student> CreateStudentAsync(Student student);
    Task<StudentDto> GetStudentByUserId(string userId);
    Task<List<int>> GetIdsByEmailsAsync(IReadOnlyCollection<string> emails, CancellationToken ct = default);
    Task<Student?> GetByUserIdAsync(string userId, CancellationToken ct = default);
}
