namespace PaStudy.Core.Helpers.FilterObjects;

public record BaseFilterRequest
{
    public const int MaxPageSize = 100;
    public const int DefaultPageSize = 10;

    public int? PageNumber { get; set; } = 1;
    public int? PageSize { get; set; } = DefaultPageSize;
    public string? SearchTerm { get; set; }
}
