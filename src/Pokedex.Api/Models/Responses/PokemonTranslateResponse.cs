namespace Pokedex.Api.Models.Responses;

public class PokemonTranslateResponse
{
    public PokemonResponse Pokemon { get; }
    public bool IsTranslated { get; }

    public PokemonTranslateResponse(PokemonResponse pokemon, bool isTranslated)
    {
        Pokemon = pokemon;
        IsTranslated = isTranslated;
    }
}