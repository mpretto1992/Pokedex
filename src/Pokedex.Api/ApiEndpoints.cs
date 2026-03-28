namespace Pokedex.Api;

public class ApiEndpoints
{
    public string PokemonSpecies { get; }
    public string Yoda { get; }
    public string Shakespeare { get; }

    public ApiEndpoints(string pokemonSpecies, string yoda, string shakespeare)
    {
        PokemonSpecies = pokemonSpecies;
        Yoda = yoda;
        Shakespeare = shakespeare;
    }
}