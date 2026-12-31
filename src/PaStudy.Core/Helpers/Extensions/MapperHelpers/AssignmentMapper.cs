using System.Collections.Immutable;
using PaStudy.Core.Entities;
using PaStudy.Core.Entities.Assignments;
using PaStudy.Core.Entities.Attachments;
using PaStudy.Core.Helpers.DTOs.Assignment;
using PaStudy.Core.Helpers.DTOs.Attachment;
using PaStudy.Core.Helpers.DTOs.Section;

namespace PaStudy.Core.Helpers.Extensions.MapperHelpers;

public static class AssignmentMapper
{
    public static AssignmentDto ToAssignmentDto(this Assignment assignment)
    {
        return new AssignmentDto
        {
            Id = assignment.Id,
            Title = assignment.Title,
            Description = assignment.Description ?? string.Empty,
            DueDate = assignment.DueDate ?? DateTime.MinValue,
            StartDate = assignment.StartDate,
            Attachments = assignment.Attachments?.Select(att => att.ToAttachmentDto()).ToImmutableArray()
              ?? ImmutableArray<AttachmentDto>.Empty,
            MaxPoints = assignment.MaxPoints,
            AssignmentType = assignment.AssignmentType
        };
    }
    public static AttachmentDto ToAttachmentDto(this Attachment attachment)
    {
        return new AttachmentDto
        {
            FileName = attachment.FileName,
            FileUrl = attachment.FileUrl,
            ContentType = attachment.ContentType
        };
    }

    public static Section ToSectionEntity(this CreateSectionDto section)
    {
        return new Section
        {
            Title = section.Title,
            Description = section.Description,
            CourseId = section.CourseId
        };
    }
}
