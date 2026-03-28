namespace Pokedex.Api.Handlers;

public interface IRequestHandler<in TRequest, TResponse>
{
    public Task<Result<TResponse>> HandleAsync(TRequest request);
}