using Pokedex.Api.Clients;
using Pokedex.Api.Mappers;
using Pokedex.Api.Models.Responses;

namespace Pokedex.Api.Handlers;

public class GetPokemonRequestHandler : IRequestHandler<string, PokemonResponse>
{
    private readonly IHttpClient _httpClient;
    private readonly ApiEndpoints _apiEndpoints;
    private readonly IResponseMapper<PokemonSpeciesResponse, PokemonResponse> _pokemonSpeciesResponseMapper;

    public GetPokemonRequestHandler(
        IHttpClient httpClient,
        ApiEndpoints apiEndpoints,
        IResponseMapper<PokemonSpeciesResponse, PokemonResponse> pokemonSpeciesResponseMapper)
    {
        _httpClient = httpClient;
        _apiEndpoints = apiEndpoints;
        _pokemonSpeciesResponseMapper = pokemonSpeciesResponseMapper;
    }

    public async Task<Result<PokemonResponse>> HandleAsync(string request)
    {
        try
        {
            var apiResponse = await _httpClient.GetAsync(_apiEndpoints.PokemonSpecies,request);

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