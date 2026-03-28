namespace Pokedex.Api;

using System.Collections.Generic;
using System.Text.Json.Serialization;

public class PokemonSpeciesResponse
{
    [JsonPropertyName("base_happiness")]
    public int BaseHappiness { get; set; }

    [JsonPropertyName("capture_rate")]
    public int CaptureRate { get; set; }

    [JsonPropertyName("color")]
    public NamedApiResource Color { get; set; }

    [JsonPropertyName("egg_groups")]
    public List<NamedApiResource> EggGroups { get; set; }

    [JsonPropertyName("evolution_chain")]
    public ApiResource EvolutionChain { get; set; }

    [JsonPropertyName("evolves_from_species")]
    public NamedApiResource EvolvesFromSpecies { get; set; }

    [JsonPropertyName("flavor_text_entries")]
    public List<FlavorTextEntry> FlavorTextEntries { get; set; }

    [JsonPropertyName("form_descriptions")]
    public List<object> FormDescriptions { get; set; }

    [JsonPropertyName("forms_switchable")]
    public bool FormsSwitchable { get; set; }

    [JsonPropertyName("gender_rate")]
    public int GenderRate { get; set; }

    [JsonPropertyName("genera")]
    public List<Genus> Genera { get; set; }

    [JsonPropertyName("generation")]
    public NamedApiResource Generation { get; set; }

    [JsonPropertyName("growth_rate")]
    public NamedApiResource GrowthRate { get; set; }

    [JsonPropertyName("habitat")]
    public NamedApiResource Habitat { get; set; }

    [JsonPropertyName("has_gender_differences")]
    public bool HasGenderDifferences { get; set; }

    [JsonPropertyName("hatch_counter")]
    public int HatchCounter { get; set; }

    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("is_baby")]
    public bool IsBaby { get; set; }

    [JsonPropertyName("is_legendary")]
    public bool IsLegendary { get; set; }

    [JsonPropertyName("is_mythical")]
    public bool IsMythical { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; }

    [JsonPropertyName("names")]
    public List<Name> Names { get; set; }

    [JsonPropertyName("order")]
    public int Order { get; set; }

    [JsonPropertyName("pal_park_encounters")]
    public List<PalParkEncounter> PalParkEncounters { get; set; }

    [JsonPropertyName("pokedex_numbers")]
    public List<PokedexNumber> PokedexNumbers { get; set; }

    [JsonPropertyName("shape")]
    public NamedApiResource Shape { get; set; }

    [JsonPropertyName("varieties")]
    public List<Variety> Varieties { get; set; }
}

public class NamedApiResource
{
    [JsonPropertyName("name")]
    public string Name { get; set; }

    [JsonPropertyName("url")]
    public string Url { get; set; }
}

public class ApiResource
{
    [JsonPropertyName("url")]
    public string Url { get; set; }
}

public class FlavorTextEntry
{
    [JsonPropertyName("flavor_text")]
    public string FlavorText { get; set; }

    [JsonPropertyName("language")]
    public NamedApiResource Language { get; set; }

    [JsonPropertyName("version")]
    public NamedApiResource Version { get; set; }
}

public class Genus
{
    [JsonPropertyName("genus")]
    public string GenusText { get; set; }

    [JsonPropertyName("language")]
    public NamedApiResource Language { get; set; }
}

public class Name
{
    [JsonPropertyName("language")]
    public NamedApiResource Language { get; set; }

    [JsonPropertyName("name")]
    public string Value { get; set; }
}

public class PalParkEncounter
{
    [JsonPropertyName("area")]
    public NamedApiResource Area { get; set; }

    [JsonPropertyName("base_score")]
    public int BaseScore { get; set; }

    [JsonPropertyName("rate")]
    public int Rate { get; set; }
}

public class PokedexNumber
{
    [JsonPropertyName("entry_number")]
    public int EntryNumber { get; set; }

    [JsonPropertyName("pokedex")]
    public NamedApiResource Pokedex { get; set; }
}

public class Variety
{
    [JsonPropertyName("is_default")]
    public bool IsDefault { get; set; }

    [JsonPropertyName("pokemon")]
    public NamedApiResource Pokemon { get; set; }
}

