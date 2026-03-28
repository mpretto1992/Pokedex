namespace Pokedex.Api.Models.Responses;

public class PokemonResponse
{
    public string Name { get; }

    public string Description { get; }
    
    public string Habitat { get; }
    
    public bool IsLegendary { get; }

    public PokemonResponse(string name, string description, string habitat, bool isLegendary)
    {
        Name =  name;
        Description = description;
        Habitat = habitat;
        IsLegendary = isLegendary;
    }
}