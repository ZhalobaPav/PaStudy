using PaStudy.Core.Entities.Assignments;
using PaStudy.Core.Helpers.DTOs.Assignment;

namespace PaStudy.Core.Interfaces.Factories;

public interface IAssignmentElementFactory
{
    Assignment CreateAssignment(CreateAssignmentDto createAssignmentDto);
}
