using System.Text.Json.Serialization;

namespace Pokedex.Api;

public class TranslateTextRequest
{
    [JsonPropertyName("text")]
    public string Text { get; set; }
}