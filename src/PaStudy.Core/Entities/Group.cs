using PaStudy.Core.Entities.Base;

namespace PaStudy.Core.Entities;

public class Group : BaseAuditableEntity
{
    public string GroupNumber { get; set; } = null!;
    public string InstitutionNumber { get; set; } = null!;
    public int Year { get; set; }
    public string Faculty { get; set; } = null!;
    public string Speciality { get; set; } = null!;

    public ICollection<Student> Students { get; set; } = null!;
    public Teacher CuratorOfGroup { get; set; } = null!;
    public int CuratorOfGroupId { get; set; }
}

