using Newtonsoft.Json;

namespace Apps.Crowdin.Models.Dtos;

public class StringCommentDto
{
    [JsonProperty("id")]
    public long Id { get; set; }

    [JsonProperty("text")]
    public string Text { get; set; } = string.Empty;

    [JsonProperty("userId")]
    public long UserId { get; set; }

    [JsonProperty("stringId")]
    public long StringId { get; set; }

    [JsonProperty("languageId")]
    public string LanguageId { get; set; } = string.Empty;

    [JsonProperty("type")]
    public string Type { get; set; } = string.Empty;

    [JsonProperty("issueType")]
    public string? IssueType { get; set; }

    [JsonProperty("issueStatus")]
    public string? IssueStatus { get; set; }

    [JsonProperty("resolvedAt")]
    public DateTimeOffset? ResolvedAt { get; set; }

    [JsonProperty("createdAt")]
    public DateTimeOffset CreatedAt { get; set; }

    [JsonProperty("isShared")]
    public bool? IsShared { get; set; }
}
