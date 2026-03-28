using System.Net;
using System.Net.Http.Json;
using Moq;
using Pokedex.Api;
using Bogus;
using Pokedex.Api.Clients;
using Pokedex.Api.Handlers;
using Pokedex.Api.Mappers;
using Pokedex.Api.Models.Responses;

namespace Pokedex.Tests;

public class GetPokemonRequestHandlerTests
{
    private Mock<IHttpClient> _httpClientMock;
    private ApiEndpoints _apiEndpoints;
    private Mock<IResponseMapper<PokemonSpeciesResponse, PokemonResponse>> _mapperMock;
    
    private IRequestHandler<string, PokemonResponse> _sut;
    
    private const string Request = "pokemonTestRequest";

    [SetUp]
    public void Setup()
    {
        _httpClientMock = new Mock<IHttpClient>();
        _apiEndpoints = new ApiEndpoints("pokemonSpecies", "yoda", "shakespeare");
        _mapperMock = new Mock<IResponseMapper<PokemonSpeciesResponse, PokemonResponse>>();

        _sut = new GetPokemonRequestHandler(_httpClientMock.Object, _apiEndpoints, _mapperMock.Object);
    }

    [Test]
    public async Task OnGetPokemonSuccessfully_GetSuccessResult()
    {
        // Arrange
        var fakePokemonSpeciesResponse = (new Faker<PokemonSpeciesResponse>()).Generate();
        var httpResponseMessage = new HttpResponseMessage { Content = JsonContent.Create(fakePokemonSpeciesResponse), StatusCode = HttpStatusCode.OK};

        _httpClientMock.Setup(x => x.GetAsync(_apiEndpoints.PokemonSpecies, Request)).ReturnsAsync(httpResponseMessage);
        _httpClientMock.Setup(x => x.GetContentFromResponseAsync<PokemonSpeciesResponse>(httpResponseMessage)).ReturnsAsync(fakePokemonSpeciesResponse);
        _mapperMock.Setup(x => x.MapFrom(fakePokemonSpeciesResponse)).Returns(It.IsAny<PokemonResponse>());
        
        // Act
        var actual = await _sut.HandleAsync(Request);
        
        // Assert
        Assert.That(actual.IsSuccessful, Is.True);
    }
    
    [Test]
    public async Task OnGetPokemonUnSuccessfully_GetErrorResult_ButNotException()
    {
        // Arrange
        var httpResponseMessage = new HttpResponseMessage { Content = new StringContent("whatever"), StatusCode = HttpStatusCode.BadRequest};

        _httpClientMock.Setup(x => x.GetAsync(_apiEndpoints.PokemonSpecies, Request)).ReturnsAsync(httpResponseMessage);
        
        // Act
        var actual = await _sut.HandleAsync(Request);
        
        // Assert
        Assert.That(actual.IsSuccessful, Is.False);
        Assert.That(actual.IsAnException, Is.False);
    }
    
    [Test]
    public async Task OnGetPokemon_WhenGenericErrorOccured_GetErrorResultAsException()
    {
        // Arrange
        _httpClientMock.Setup(x => x.GetAsync(_apiEndpoints.PokemonSpecies, Request)).Throws(new Exception("Error"));
        
        // Act
        var actual = await _sut.HandleAsync(Request);
        
        // Assert
        Assert.That(actual.IsSuccessful, Is.False);
        Assert.That(actual.IsAnException, Is.True);
    }
}