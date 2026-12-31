using Microsoft.AspNetCore.Http;

namespace PaStudy.Core.Helpers.DTOs.Attachment;

// ARCH-DEVIATION AD-02: IFormFile is an ASP.NET type; Core should accept a Stream and metadata.
public class CreateAttachmentRequest
{
    public IFormFile File { get; set; } = null!;
    public int AssignmentId { get; set; }
}
