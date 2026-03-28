using Pokedex.Api;
using Pokedex.Api.Mappers;
using Pokedex.Api.Models.Responses;

namespace Pokedex.Tests;

public class PokemonSpeciesResponseMapperTests
{
    private IResponseMapper<PokemonSpeciesResponse, PokemonResponse> _sut;
    
    [SetUp]
    public void Setup()
    {
        _sut = new PokemonSpeciesResponseMapper();
    }

    [Test]
    public void When_PokemonHasEnglishFlavorText_ReturnCorrectMappingWithEnglishDescription()
    {
        // Arrange
        var pokemonSpeciesResponse = new PokemonSpeciesResponse
        {
            Name = "pokemonTest", 
            FlavorTextEntries =
            [
                new FlavorTextEntry { Language = new NamedApiResource { Name = "jp" }, FlavorText = "A description in japanese" },
                new FlavorTextEntry { Language = new NamedApiResource { Name = "en" }, FlavorText = "A description in english" }
            ],
            Habitat = new NamedApiResource {Name = "habitatTest"},
            IsLegendary = true
        };
        
        // Act
        var actual = _sut.MapFrom(pokemonSpeciesResponse);
        
        // Assert
        Assert.That(actual.Name, Is.EqualTo(pokemonSpeciesResponse.Name));
        Assert.That(actual.Description, Is.EqualTo(pokemonSpeciesResponse.FlavorTextEntries.Last().FlavorText));
        Assert.That(actual.Habitat, Is.EqualTo(pokemonSpeciesResponse.Habitat.Name));
        Assert.That(actual.IsLegendary, Is.EqualTo(pokemonSpeciesResponse.IsLegendary));
    }
    
    
    [Test]
    public void When_PokemonDoesNotHaveEnglishFlavorText_ReturnCorrectMappingWithFirstDescription()
    {
        // Arrange
        var pokemonSpeciesResponse = new PokemonSpeciesResponse
        {
            Name = "pokemonTest", 
            FlavorTextEntries =
            [
                new FlavorTextEntry { Language = new NamedApiResource { Name = "jp" }, FlavorText = "A description in japanese" },
                new FlavorTextEntry { Language = new NamedApiResource { Name = "it" }, FlavorText = "A description in italian" }
            ],
            Habitat = new NamedApiResource {Name = "habitatTest"},
            IsLegendary = true
        };
        
        // Act
        var actual = _sut.MapFrom(pokemonSpeciesResponse);
        
        // Assert
        Assert.That(actual.Name, Is.EqualTo(pokemonSpeciesResponse.Name));
        Assert.That(actual.Description, Is.EqualTo(pokemonSpeciesResponse.FlavorTextEntries.First().FlavorText));
        Assert.That(actual.Habitat, Is.EqualTo(pokemonSpeciesResponse.Habitat.Name));
        Assert.That(actual.IsLegendary, Is.EqualTo(pokemonSpeciesResponse.IsLegendary));
    }
}