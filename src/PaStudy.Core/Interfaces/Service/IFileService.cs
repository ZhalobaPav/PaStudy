using Microsoft.AspNetCore.Http;
using PaStudy.Core.Helpers.DTOs.Attachment;

namespace PaStudy.Core.Interfaces.Service;

// ARCH-DEVIATION AD-02: IFormFile is an ASP.NET type; Core should accept a Stream and metadata.
public interface IFileService
{
    Task<CreateAttachmentDto> SaveFileAsync(IFormFile file);
}
