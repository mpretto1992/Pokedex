namespace Pokedex.Api;

public class PokemonSpeciesResponseMapper : IResponseMapper<PokemonSpeciesResponse, PokemonResponse>
{
    public PokemonResponse MapFrom(PokemonSpeciesResponse pokemonSpeciesResponse)
    {
        return new PokemonResponse(
            name: pokemonSpeciesResponse.Name,
            description: GetDescription(pokemonSpeciesResponse.FlavorTextEntries),
            habitat: pokemonSpeciesResponse.Habitat.Name,
            isLegendary: pokemonSpeciesResponse.IsLegendary);
    }

    private string GetDescription(List<FlavorTextEntry> flavorTextEntries)
    {
        var englishEntry = flavorTextEntries.FirstOrDefault(flavorText => flavorText.Language.Name == "en");
        
        return englishEntry != null 
            ? englishEntry.FlavorText 
            : flavorTextEntries.First().FlavorText;
    }
}