namespace Pokedex.Api;

public interface IHttpClient: IDisposable
{
    Task<HttpResponseMessage> GetAsync(string request);

    Task<T> GetContentFromResponseAsync<T>(HttpResponseMessage httpResponseMessage);
}