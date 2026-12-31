using PaStudy.Core.Entities.Base;
using PaStudy.Core.Helpers.Enums;

namespace PaStudy.Core.Entities.ConnectionEntities;

public class Enrollment : BaseAuditableEntity
{
    public decimal? FinalGrade { get; set; }
    public double Progress { get; set; }
    public EnrollmentStatus Status { get; set; } = EnrollmentStatus.Active;

    public int StudentId { get; set; }
    public Student Student { get; set; } = null!;
    public int CourseId { get; set; }
    public Course Course { get; set; } = null!;
}

