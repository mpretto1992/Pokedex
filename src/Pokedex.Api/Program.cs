using System.Net;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Pokedex.Api;

var builder = WebApplication.CreateBuilder(args);
var services = builder.Services;

var configuration = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .Build();

var apiEndpoints= configuration.GetSection("apiEndpoints").Get<ApiEndpoints>();

services.AddSingleton(apiEndpoints);
services.AddSingleton<IResponseMapper<PokemonSpeciesResponse, PokemonResponse>, PokemonSpeciesResponseMapper>();

var app = builder.Build();

app.MapGet("/health", () => HttpStatusCode.OK);

app.Run();