using System.Collections.Immutable;
using PaStudy.Core.Helpers.DTOs.Users;
using PaStudy.Core.Helpers.Enums;
using PaStudy.Core.Helpers.Extensions.MapperHelpers;
using PaStudy.Core.Helpers.FilterObjects;
using PaStudy.Core.Helpers.FilterObjects.UserFilters;
using PaStudy.Core.Interfaces.Repository;
using PaStudy.Core.Interfaces.Service;

namespace PaStudy.Core.Services;

public class UserService : IUserService
{
    private readonly IStudentRepository _studentRepository;
    private readonly ITeacherRepository _teacherRepository;

    public UserService(IStudentRepository studentRepository, ITeacherRepository teacherRepository)
    {
        _studentRepository = studentRepository;
        _teacherRepository = teacherRepository;
    }

    public async Task<ImmutableArray<UserProfileResponseDto>> GetUsers(UserFilter userFilter, string userId, CancellationToken cancellationToken)
    {
        var filter = userFilter.FilterUserProfile ??= FilterUserProfile.OnlyStudents;
        var profiles = new List<UserProfileResponseDto>();
        var take = userFilter.PageSize ?? BaseFilterRequest.DefaultPageSize;
        var skip = ((userFilter.PageNumber ?? 1) - 1) * take;

        // Queries run one after another: a DbContext cannot serve two at once.
        if (filter is FilterUserProfile.OnlyStudents or FilterUserProfile.Both)
        {
            var students = await _studentRepository.GetStudentsAsync(userFilter, skip, take, cancellationToken);
            profiles.AddRange(students.Select(s => s.ToUserProfile()));
        }

        if (filter == FilterUserProfile.Both)
        {
            // Teachers follow the students, so their pages start where the students end.
            skip = Math.Max(0, skip - await _studentRepository.CountStudentsAsync(userFilter, cancellationToken));
            take -= profiles.Count;
        }

        if (filter is FilterUserProfile.OnlyTeachers or FilterUserProfile.Both && take > 0)
        {
            var teachers = await _teacherRepository.GetTeachersAsync(userFilter, skip, take, cancellationToken);
            profiles.AddRange(teachers.Select(t => t.ToUserProfile()));
        }

        // Registration is public, so only teachers may see personal contacts.
        var canSeeContacts = await _teacherRepository.GetByUserIdAsync(userId, cancellationToken) != null;
        if (!canSeeContacts)
        {
            foreach (var profile in profiles)
            {
                profile.Email = null;
                profile.PhoneNumber = null;
                profile.DateOfBirth = null;
            }
        }

        return profiles.ToImmutableArray();
    }
}
