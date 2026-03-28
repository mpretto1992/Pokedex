using System.Net.Http.Json;
using Pokedex.Api;

namespace Pokedex.Api;

public class GetPokemonRequestHandler : IRequestHandler<string, PokemonResponse>
{
    private readonly IHttpClient _httpClient;
    private readonly IResponseMapper<PokemonSpeciesResponse, PokemonResponse> _pokemonSpeciesResponseMapper;

    public GetPokemonRequestHandler(
        IHttpClient httpClient,
        IResponseMapper<PokemonSpeciesResponse, PokemonResponse> pokemonSpeciesResponseMapper)
    {
        _httpClient = httpClient;
        _pokemonSpeciesResponseMapper = pokemonSpeciesResponseMapper;
    }

    public async Task<Result<PokemonResponse>> HandleAsync(string request)
    {
        try
        {
            var apiResponse = await _httpClient.GetAsync(request);

            if (apiResponse.IsSuccessStatusCode)
            {
                var pokemonSpeciesResponse = await _httpClient.GetContentFromResponseAsync<PokemonSpeciesResponse>(apiResponse);
                var pokemonResponse = _pokemonSpeciesResponseMapper.MapFrom(pokemonSpeciesResponse);
                return Result<PokemonResponse>.CreateSuccess(pokemonResponse);
            }

            return Result<PokemonResponse>.CreateError("Pokemon not founded.");
        }
        catch (Exception)
        {
            return Result<PokemonResponse>.CreateError("An error occured on getting pokemon information.", true);
        }
    }
}