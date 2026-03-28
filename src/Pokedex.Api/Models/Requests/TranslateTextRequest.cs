using System.Text.Json.Serialization;

namespace Pokedex.Api.Models.Requests;

public class TranslateTextRequest
{
    [JsonPropertyName("text")]
    public string Text { get; set; }
}