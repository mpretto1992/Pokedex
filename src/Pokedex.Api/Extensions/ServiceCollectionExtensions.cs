using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Pokedex.Api.Clients;
using Pokedex.Api.Handlers;
using Pokedex.Api.Mappers;
using Pokedex.Api.Models.Responses;

namespace Pokedex.Api.Extensions;

public static class ServiceCollectionExtensions
{
    public static void AddPokemonServices(this IServiceCollection serviceCollection, IConfigurationRoot configuration)
    {
        serviceCollection.AddSingleton(configuration.GetSection("apiEndpoints").Get<ApiEndpoints>());
        serviceCollection.AddSingleton<IHttpClient, PokemonApiClient>();
        serviceCollection.AddSingleton<IResponseMapper<PokemonSpeciesResponse, PokemonResponse>, PokemonSpeciesResponseMapper>();
        serviceCollection.AddSingleton<IRequestHandler<string, PokemonResponse>, GetPokemonRequestHandler>();
        serviceCollection.AddSingleton<IRequestHandler<string, PokemonTranslateResponse>, GetPokemonTranslatedRequestHandler>();
    }
}