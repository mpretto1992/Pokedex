using System.Net.Http.Json;

namespace Pokedex.Api.Clients;

public class PokemonApiClient : IHttpClient
{
    private readonly HttpClient _httpClient;
    
    public PokemonApiClient()
    {
        _httpClient = new HttpClient();
    }
    
    public Task<HttpResponseMessage> GetAsync(string url, string content)
    {
        return _httpClient.GetAsync($"{url}/{content}");
    }

    public async Task<T> GetContentFromResponseAsync<T>(HttpResponseMessage httpResponseMessage)
    {
        return (T)(await httpResponseMessage.Content.ReadFromJsonAsync(typeof(T)));
    }

    public Task<HttpResponseMessage> PostAsync<T>(string url, T content)
    {
        return _httpClient.PostAsJsonAsync(url, content);
    }

    public void Dispose()
    {
        _httpClient.Dispose();
    }
}