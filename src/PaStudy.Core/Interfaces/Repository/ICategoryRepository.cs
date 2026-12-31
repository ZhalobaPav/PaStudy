using System.Collections.Immutable;
using PaStudy.Core.Entities;
using PaStudy.Core.Helpers.DTOs.Category;

namespace PaStudy.Core.Interfaces.Repository;

public interface ICategoryRepository
{
    // ARCH-DEVIATION AD-08: exposes EF entities; return DTOs.
    Task<ImmutableArray<Category>> GetAllCategories(CancellationToken ct);
    Task CreateCategoryAsync(CreateCategoryDto categoryDto, CancellationToken ct);
}
