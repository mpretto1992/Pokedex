using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Pokedex.Api.Handlers;
using Pokedex.Api.Models.Responses;

namespace Pokedex.Api.Extensions;

public static class RouteGroupBuilderExtensions
{
    public static RouteGroupBuilder MapGetPokemon(this RouteGroupBuilder group)
    {
        group.MapGet("/{pokemonName}",
            async (string pokemonName, IRequestHandler<string, PokemonResponse> requestHandler) =>
            {
                var result = await requestHandler.HandleAsync(pokemonName);
        
                if(result.IsSuccessful)
                    return Results.Ok(result.Success);

                return result.IsAnException
                    ? Results.InternalServerError(result.Error)
                    : Results.NotFound(result.Error);
            });

        return group;
    }

    public static RouteGroupBuilder MapGetPokemonTranslated(this RouteGroupBuilder group)
    {
        group.MapGet("/translated/{pokemonName}",
            async (string pokemonName, IRequestHandler<string, PokemonTranslateResponse> requestHandler) =>
            {
                var result = await requestHandler.HandleAsync(pokemonName);

                if (result.IsSuccessful)
                    return Results.Ok(result.Success);

                return result.IsAnException
                    ? Results.InternalServerError(result.Error)
                    : Results.NotFound(result.Error);
            });

        return group;
    }
}