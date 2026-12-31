using PaStudy.Core.Helpers.DTOs.Assignment;
using PaStudy.Core.Helpers.Enums;

namespace PaStudy.Core.Helpers.DTOs.Section;

public class SectionAssignmentDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public AssignmentType AssignmentType { get; set; }
    public AssignmentStatus Status { get; set; }
}
