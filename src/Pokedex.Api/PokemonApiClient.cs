using System.Net.Http.Json;

namespace Pokedex.Api;

public class PokemonApiClient : IHttpClient
{
    private readonly HttpClient _httpClient;
    private readonly ApiEndpoints _apiEndpoints;
    
    public PokemonApiClient(ApiEndpoints  apiEndpoints)
    {
        _httpClient = new HttpClient();
        _apiEndpoints = apiEndpoints;
    }
    
    public Task<HttpResponseMessage> GetAsync(string request)
    {
        return _httpClient.GetAsync($"{_apiEndpoints.PokemonSpecies}/{request}");
    }

    public async Task<T> GetContentFromResponseAsync<T>(HttpResponseMessage httpResponseMessage)
    {
        return (T)(await httpResponseMessage.Content.ReadFromJsonAsync(typeof(T)));
    }

    public void Dispose()
    {
        _httpClient.Dispose();
    }
}