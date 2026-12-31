using Microsoft.AspNetCore.Http;
using PaStudy.Core.Helpers.DTOs.Attachment;

namespace PaStudy.Core.Interfaces.Factories;

// ARCH-DEVIATION AD-02: IFormFile is an ASP.NET type; Core should accept a Stream and metadata.
public interface IUploadFactory
{
    Task<CreateAttachmentDto> CreateDtoAsync(IFormFile file, string savedUrl, int? width = null, int? height = null);
}
