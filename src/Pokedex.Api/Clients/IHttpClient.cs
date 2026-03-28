namespace Pokedex.Api.Clients;

public interface IHttpClient: IDisposable
{
    Task<HttpResponseMessage> GetAsync(string url, string content);

    Task<T> GetContentFromResponseAsync<T>(HttpResponseMessage httpResponseMessage);

    Task<HttpResponseMessage> PostAsync<T>(string url, T content);
}