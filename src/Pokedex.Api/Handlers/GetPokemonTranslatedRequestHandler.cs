using Pokedex.Api.Clients;
using Pokedex.Api.Extensions;
using Pokedex.Api.Models.Requests;
using Pokedex.Api.Models.Responses;

namespace Pokedex.Api.Handlers;

public class GetPokemonTranslatedRequestHandler : IRequestHandler<string, PokemonTranslateResponse>
{
    private readonly IHttpClient _httpClient;
    private readonly ApiEndpoints _apiEndpoints;
    private readonly IRequestHandler<string, PokemonResponse> _pokemonRequestHandler;
    
    public GetPokemonTranslatedRequestHandler(
        IHttpClient httpClient,
        ApiEndpoints apiEndpoints,
        IRequestHandler<string, PokemonResponse>  pokemonRequestHandler)
    {   
        _httpClient = httpClient;
        _apiEndpoints = apiEndpoints;
        _pokemonRequestHandler = pokemonRequestHandler;
    }
    
    public async Task<Result<PokemonTranslateResponse>> HandleAsync(string request)
    {
        var pokemonResponseResult = await _pokemonRequestHandler.HandleAsync(request);
    
        if (pokemonResponseResult.IsSuccessful)
        {
            try
            {
                var pokemonResponse = pokemonResponseResult.Success;
                var translateTextRequest = new TranslateTextRequest() { Text = pokemonResponse.Description };

                var apiResponse = pokemonResponse.HabitatIsCave() || pokemonResponse.IsLegendary
                    ? await _httpClient.PostAsync(_apiEndpoints.Yoda, translateTextRequest)
                    : await _httpClient.PostAsync(_apiEndpoints.Shakespeare, translateTextRequest);

                if (apiResponse.IsSuccessStatusCode)
                {
                    var translateTextResponse = await _httpClient.GetContentFromResponseAsync<TranslateTextResponse>(apiResponse);
                    var pokemonTranslateResponse = new PokemonTranslateResponse(
                        new PokemonResponse(
                            name: pokemonResponse.Name,
                            description: translateTextResponse.Contents.Translated,
                            habitat: pokemonResponse.Habitat,
                            isLegendary: pokemonResponse.IsLegendary),
                        true);
                    return Result<PokemonTranslateResponse>.CreateSuccess(pokemonTranslateResponse);
                }
                
                return Result<PokemonTranslateResponse>.CreateSuccess(new PokemonTranslateResponse(pokemonResponse, false));
            }
            
            catch (Exception)
            {
                return Result<PokemonTranslateResponse>.CreateError("An error occured on getting pokemon information.", true);
            }
        }

        return Result<PokemonTranslateResponse>.CreateError(pokemonResponseResult.Error, pokemonResponseResult.IsAnException);
    }
}