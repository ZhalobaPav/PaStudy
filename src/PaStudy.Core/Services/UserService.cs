using PaStudy.Core.Helpers.DTOs.Users;
using PaStudy.Core.Helpers.Enums;
using PaStudy.Core.Helpers.Extensions.MapperHelpers;
using PaStudy.Core.Helpers.FilterObjects.UserFilters;
using PaStudy.Core.Interfaces.Repository;
using PaStudy.Core.Interfaces.Service;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.IO;

namespace PaStudy.Core.Services;

public class UserService: IUserService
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

        // Queries run one after another: a DbContext cannot serve two at once.
        if (filter is FilterUserProfile.OnlyStudents or FilterUserProfile.Both)
        {
            var students = await _studentRepository.GetStudents(cancellationToken, userFilter);
            profiles.AddRange(students.Select(s => s.ToUserProfile()));
        }

        if (filter is FilterUserProfile.OnlyTeachers or FilterUserProfile.Both)
        {
            var teachers = await _teacherRepository.GetTeachers(cancellationToken, userFilter);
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
