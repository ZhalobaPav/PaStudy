using System.Collections.Immutable;
using PaStudy.Core.Entities.Attachments;
using PaStudy.Core.Helpers.DTOs.Attachment;

namespace PaStudy.Core.Interfaces.Service;

public interface IAttachmentService
{
    Task<ImmutableArray<Attachment>> UploadAttachmentsAsync(IEnumerable<CreateAttachmentDto> attachments);
}
