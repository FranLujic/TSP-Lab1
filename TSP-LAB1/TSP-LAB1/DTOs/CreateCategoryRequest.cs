using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace TSP_LAB1.DTOs;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed class CreateCategoryRequest
{
    [Required]
    [MaxLength(80)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(80)]
    [RegularExpression(@"^[a-z0-9]+(-[a-z0-9]+)*$")]
    public string Slug { get; set; } = string.Empty;

    [Required]
    [Range(0, 9999)]
    [JsonNumberHandling(JsonNumberHandling.Strict)]
    public int? SortOrder { get; set; }

    [Range(1, int.MaxValue)]
    [JsonNumberHandling(JsonNumberHandling.Strict)]
    public int? ParentCategoryId { get; set; }
}