using PaStudy.Core.Entities.Base;
using PaStudy.Core.Entities.ConnectionEntities;

namespace PaStudy.Core.Entities;

public class Course : BaseAuditableEntity
{
    public string Title { get; set; } = null!;
    public string? Description { get; set; }
    public int? CategoryId { get; set; }
    public Category? Category { get; set; }
    public ICollection<Enrollment> Enrollments { get; set; } = null!;
    public ICollection<TeacherCourses> TeacherCourses { get; set; } = null!;
    public ICollection<Section> Sections { get; set; } = null!;
}

