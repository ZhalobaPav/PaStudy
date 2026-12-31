using System.Collections.Immutable;
using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PaStudy.Core.Entities;
using PaStudy.Core.Entities.ConnectionEntities;
using PaStudy.Core.Helpers.DTOs.Group;
using PaStudy.Core.Helpers.DTOs.Teacher;
using PaStudy.Core.Helpers.FilterObjects.UserFilters;
using PaStudy.Core.Interfaces.Repository;
using PaStudy.Infrastructure.Data;
using PaStudy.Infrastructure.Extensions;
using PaStudy.Infrastructure.Models;

namespace PaStudy.Infrastructure.Repositories;

public class TeacherRepository : ITeacherRepository
{
    private readonly PaStudyDbContext _dbContext;
    private readonly UserManager<ApplicationUser> _userManager;

    public TeacherRepository(PaStudyDbContext dbContext, UserManager<ApplicationUser> userManager)
    {
        _dbContext = dbContext;
        _userManager = userManager;
    }
    public async Task<ImmutableArray<TeacherDto>> GetTeachersAsync(UserFilter userFilter, int skip, int take, CancellationToken cancellationToken)
    {
        var query = _dbContext.Set<Teacher>().AsNoTracking();
        if (userFilter.CourseId.HasValue)
        {
            query = query.Where(t => t.TeacherCourses.Any(c => c.CourseId == userFilter.CourseId.Value));
        }
        foreach (var word in userFilter.SearchWords())
        {
            query = query.Where(t => t.FirstName.Contains(word) || t.LastName.Contains(word) || t.MiddleName.Contains(word));
        }
        var teachers = await query
            .OrderBy(t => t.LastName)
            .ThenBy(t => t.FirstName)
            .ThenBy(t => t.Id)
            .Skip(skip)
            .Take(take)
            .Join(
                _userManager.Users,
                teacher => teacher.UserId,
                user => user.Id,
                (teacher, user) => new { teacher, user })
            .Select(x => new TeacherDto()
            {
                Id = x.teacher.Id,
                FirstName = x.teacher.FirstName,
                LastName = x.teacher.LastName,
                MiddleName = x.teacher.MiddleName,
                Group = x.teacher.GroupOfCurator == null ? null : new GroupDto()
                {
                    Id = x.teacher.GroupOfCurator.Id,
                    GroupNumber = x.teacher.GroupOfCurator.GroupNumber,
                    InstitutionNumber = x.teacher.GroupOfCurator.InstitutionNumber,
                    Faculty = x.teacher.GroupOfCurator.Faculty,
                    Speciality = x.teacher.GroupOfCurator.Speciality
                },
                Email = x.user.Email,
                PhoneNumber = x.user.PhoneNumber
            }).ToImmutableArrayAsync(cancellationToken);
        return teachers;
    }
    // ARCH-DEVIATION AD-14: business checks belong in a Core service.
    public async Task<Teacher> CreateTeacherAsync(CreateTeacherDto teacherDto)
    {
        var teachers = _dbContext.Set<Teacher>();
        var groups = _dbContext.Set<Group>();
        bool userAlreadyHasTeacher = await teachers
            .AnyAsync(s => s.UserId == teacherDto.UserId);

        if (userAlreadyHasTeacher)
            throw new InvalidOperationException("User already has an associated student profile.");

        bool groupExists = await groups
            .AnyAsync(g => g.Id == teacherDto.GroupId);

        var teacher = new Teacher
        {
            UserId = teacherDto.UserId,
            LastName = teacherDto.LastName,
            FirstName = teacherDto.FirstName,
            MiddleName = teacherDto.MiddleName,
            GroupId = teacherDto.GroupId
        };

        await teachers.AddAsync(teacher);
        await _dbContext.SaveChangesAsync();
        return teacher;
    }
    public async Task<Teacher?> GetByUserIdAsync(string userId, CancellationToken ct = default)
    {
        return await _dbContext.Set<Teacher>()
            .FirstOrDefaultAsync(t => t.UserId == userId, ct);
    }


    // ARCH-DEVIATION AD-14: business checks belong in a Core service.
    public bool IsTeacher(ClaimsPrincipal user)
    {
        var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId == null)
        {
            return false;
        }
        var isTeacher = user.IsInRole("Teacher");
        return isTeacher;
    }

    public async Task<List<int>> GetExistingIdsAsync(IReadOnlyCollection<int> teacherIds, CancellationToken ct = default)
    {
        return await _dbContext.Set<Teacher>()
            .Where(t => teacherIds.Contains(t.Id))
            .Select(t => t.Id)
            .ToListAsync(ct);
    }
    public async Task<bool> TeachesCourseAsync(string userId, int courseId, CancellationToken ct = default)
    {
        return await _dbContext.Set<TeacherCourses>()
            .AnyAsync(tc => tc.Teacher.UserId == userId && tc.CourseId == courseId, ct);
    }

    public async Task<bool> CanTeacherManageCourse(int teacherId, int courseId)
    {
        var teacherCourses = _dbContext.Set<TeacherCourses>();

        return await teacherCourses
            .AnyAsync(tc => tc.TeacherId == teacherId && tc.CourseId == courseId);
    }

    // ARCH-DEVIATION AD-14: business checks belong in a Core service.
    public async Task<bool> CanUserManageCourse(ClaimsPrincipal user, int courseId)
    {
        var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId == null)
        {
            return false;
        }
        var isTeacher = user.IsInRole("Teacher");
        if (!isTeacher)
        {
            return false;
        }
        var teacherCourses = _dbContext.Set<TeacherCourses>();

        return await teacherCourses
            .AnyAsync(tc => tc.Teacher.UserId == userId && tc.CourseId == courseId);
    }
}
