using System.Text.Json.Serialization;

public class BetRule
{
    [JsonPropertyName("rule")]
    public string Rule { get; set; } = string.Empty;
}