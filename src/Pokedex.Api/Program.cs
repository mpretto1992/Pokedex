using System.Net;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Pokedex.Api;
using Pokedex.Api.Clients;
using Pokedex.Api.Handlers;
using Pokedex.Api.Mappers;
using Pokedex.Api.Models.Responses;

var builder = WebApplication.CreateBuilder(args);
var services = builder.Services;

var configuration = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .Build();

var apiEndpoints= configuration.GetSection("apiEndpoints").Get<ApiEndpoints>();

services.AddSingleton(apiEndpoints);
services.AddSingleton<IHttpClient, PokemonApiClient>();
services.AddSingleton<IResponseMapper<PokemonSpeciesResponse, PokemonResponse>, PokemonSpeciesResponseMapper>();
services.AddSingleton<IRequestHandler<string, PokemonResponse>, GetPokemonRequestHandler>();
services.AddSingleton<IRequestHandler<string, PokemonTranslateResponse>, GetPokemonTranslatedRequestHandler>();

var app = builder.Build();

app.MapGet("/health", () => HttpStatusCode.OK);

app.MapGet("/pokemon/{pokemonName}",
    async (string pokemonName, IRequestHandler<string, PokemonResponse> requestHandler) =>
    {
        var result = await requestHandler.HandleAsync(pokemonName);
        
        if(result.IsSuccessful)
            return Results.Ok(result.Success);

        return result.IsAnException
            ? Results.InternalServerError(result.Error)
            : Results.NotFound(result.Error);
    });

app.MapGet("/pokemon/translated/{pokemonName}",
    async (string pokemonName, IRequestHandler<string, PokemonTranslateResponse> requestHandler) =>
    {
        var result = await requestHandler.HandleAsync(pokemonName);

        if (result.IsSuccessful)
            return Results.Ok(result.Success);

        return result.IsAnException
            ? Results.InternalServerError(result.Error)
            : Results.NotFound(result.Error);
    });

app.Run();