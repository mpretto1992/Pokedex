using System.Net;
using System.Net.Http.Json;
using Moq;
using Pokedex.Api;
using Pokedex.Api.Clients;
using Pokedex.Api.Handlers;
using Pokedex.Api.Models.Requests;
using Pokedex.Api.Models.Responses;

namespace Pokedex.Tests;

public class GetPokemonTranslatedRequestHandlerTests
{
    private Mock<IHttpClient> _httpClientMock;
    private ApiEndpoints _apiEndpoints;
    private Mock<IRequestHandler<string, PokemonResponse>> _requestHandlerMock;
    
    private IRequestHandler<string, PokemonTranslateResponse> _sut;
    
    private const string Request = "pokemonTestRequest";

    [SetUp]
    public void Setup()
    {
        _httpClientMock = new Mock<IHttpClient>();
        _apiEndpoints = new ApiEndpoints("pokemonSpecies", "yoda", "shakespeare");
        _requestHandlerMock = new Mock<IRequestHandler<string, PokemonResponse>>();

        _sut = new GetPokemonTranslatedRequestHandler(_httpClientMock.Object, _apiEndpoints, _requestHandlerMock.Object);
    }

    [TestCase("cave", false)]
    [TestCase("not_cave", true)]
    [TestCase("cave", true)]
    [TestCase("not_cave", false)]
    public async Task OnGetPokemonSuccessfully_AndTranslatedDescription_GetSuccessResult(string habitat, bool isLegendary)
    {
        // Arrange
        var pokemonResponse = new PokemonResponse("pokemonName", "pokemonDescription", habitat, isLegendary);
        var resultSuccess = Result<PokemonResponse>.CreateSuccess(pokemonResponse);
        var translateTextResponse = new TranslateTextResponse { Contents = new Contents { Translated = "translatedText" } };
        var httpResponseMessage = new HttpResponseMessage { Content = JsonContent.Create(translateTextResponse), StatusCode = HttpStatusCode.OK};
        
        _requestHandlerMock.Setup(x => x.HandleAsync(Request)).ReturnsAsync(resultSuccess);
        
        if(habitat != "cave" && !isLegendary)
            _httpClientMock
                .Setup(x => x.PostAsync(_apiEndpoints.Shakespeare, It.Is<TranslateTextRequest>(y => y.Text == pokemonResponse.Description)))
                .ReturnsAsync(httpResponseMessage);
        else
            _httpClientMock
                .Setup(x => x.PostAsync(_apiEndpoints.Yoda, It.Is<TranslateTextRequest>(y => y.Text == pokemonResponse.Description)))
                .ReturnsAsync(httpResponseMessage);
        
        _httpClientMock.Setup(x => x.GetContentFromResponseAsync<TranslateTextResponse>(httpResponseMessage)).ReturnsAsync(translateTextResponse);
        
        // Act
        var actual = await _sut.HandleAsync(Request);
        
        // Assert
        Assert.That(actual.IsSuccessful, Is.True);
        Assert.That(actual.Success.IsTranslated, Is.True);
        Assert.That(actual.Success.Pokemon.Description, Is.EqualTo(translateTextResponse.Contents.Translated));
    }
    
    [Test]
    public async Task OnGetPokemonSuccessfully_ButNoTranslatedDescription_GetOriginalSuccessResult()
    {
        // Arrange
        var pokemonResponse = new PokemonResponse("pokemonName", "pokemonDescription", "not_cave", false);
        var resultSuccess = Result<PokemonResponse>.CreateSuccess(pokemonResponse);
        var httpResponseMessage = new HttpResponseMessage { Content = new StringContent("whatever"), StatusCode = HttpStatusCode.BadRequest};
        
        _requestHandlerMock.Setup(x => x.HandleAsync(Request)).ReturnsAsync(resultSuccess);
        _httpClientMock
            .Setup(x => x.PostAsync(_apiEndpoints.Shakespeare, It.Is<TranslateTextRequest>(y => y.Text == pokemonResponse.Description)))
            .ReturnsAsync(httpResponseMessage);
        
        // Act
        var actual = await _sut.HandleAsync(Request);
        
        // Assert
        Assert.That(actual.IsSuccessful, Is.True);
        Assert.That(actual.Success.IsTranslated, Is.False);
    }
    
    [Test]
    public async Task OnGetPokemonSuccessfully_AndThenGenericErrorOccured_GetErrorResultAsException()
    {
        // Arrange
        var pokemonResponse = new PokemonResponse("pokemonName", "pokemonDescription", "not_cave", false);
        var resultSuccess = Result<PokemonResponse>.CreateSuccess(pokemonResponse);
        
        _requestHandlerMock.Setup(x => x.HandleAsync(Request)).ReturnsAsync(resultSuccess);
        _httpClientMock
            .Setup(x => x.PostAsync(_apiEndpoints.Shakespeare, It.Is<TranslateTextRequest>(y => y.Text == pokemonResponse.Description)))
            .Throws(new Exception("Error"));
        
        // Act
        var actual = await _sut.HandleAsync(Request);
        
        // Assert
        Assert.That(actual.IsSuccessful, Is.False);
        Assert.That(actual.IsAnException, Is.True);
    }
    
    [Test]
    public async Task OnFailToGetPokemon_GetErrorResult()
    {
        // Arrange
        var resultError = Result<PokemonResponse>.CreateError("no pokemon");
        
        _requestHandlerMock.Setup(x => x.HandleAsync(Request)).ReturnsAsync(resultError);
        
        // Act
        var actual = await _sut.HandleAsync(Request);
        
        // Assert
        Assert.That(actual.IsSuccessful, Is.False);
    }
}