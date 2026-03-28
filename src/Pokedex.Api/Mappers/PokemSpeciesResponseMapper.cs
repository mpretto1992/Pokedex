using Pokedex.Api.Models.Responses;

namespace Pokedex.Api.Mappers;

public class PokemonSpeciesResponseMapper : IResponseMapper<PokemonSpeciesResponse, PokemonResponse>
{
    private const string LanguageName = "en";
    
    public PokemonResponse MapFrom(PokemonSpeciesResponse pokemonSpeciesResponse)
    {
        return new PokemonResponse(
            name: pokemonSpeciesResponse.Name,
            description: GetDescription(pokemonSpeciesResponse.FlavorTextEntries),
            habitat: pokemonSpeciesResponse.Habitat.Name,
            isLegendary: pokemonSpeciesResponse.IsLegendary);
    }

    private static string GetDescription(List<FlavorTextEntry> flavorTextEntries)
    {
        var englishEntry = flavorTextEntries.FirstOrDefault(flavorText => flavorText.Language.Name == LanguageName);
        
        return englishEntry != null 
            ? englishEntry.FlavorText 
            : flavorTextEntries.First().FlavorText;
    }
}