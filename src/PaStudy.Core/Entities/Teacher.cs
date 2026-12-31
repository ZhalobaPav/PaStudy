using PaStudy.Core.Entities.Base;
using PaStudy.Core.Entities.ConnectionEntities;

namespace PaStudy.Core.Entities;

public class Teacher : BaseAuditableEntity
{
    public string UserId { get; set; } = null!;

    public string LastName { get; set; } = null!;
    public string FirstName { get; set; } = null!;
    public string MiddleName { get; set; } = null!;
    public Group? GroupOfCurator { get; set; }
    public int? GroupId { get; set; }
    public ICollection<TeacherCourses> TeacherCourses { get; set; } = null!;
}

