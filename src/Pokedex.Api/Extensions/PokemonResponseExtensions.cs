using Pokedex.Api.Models.Responses;

namespace Pokedex.Api.Extensions;

public static class PokemonResponseExtensions
{
    public static bool HabitatIsCave(this PokemonResponse pokemonResponse) =>
        pokemonResponse.Habitat == "cave";
}