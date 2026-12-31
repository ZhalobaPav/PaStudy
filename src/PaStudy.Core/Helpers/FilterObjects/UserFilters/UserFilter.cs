using PaStudy.Core.Helpers.Enums;

namespace PaStudy.Core.Helpers.FilterObjects.UserFilters;

public record UserFilter : BaseFilterRequest
{
    public FilterUserProfile? FilterUserProfile { get; set; }
    public int? CourseId { get; set; }

    public string[] SearchWords() =>
        SearchTerm?.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries) ?? [];
}
