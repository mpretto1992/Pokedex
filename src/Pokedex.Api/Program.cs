using System.Net;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Pokedex.Api.Extensions;

var builder = WebApplication.CreateBuilder(args);
var services = builder.Services;

var configuration = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .Build();

services.AddPokemonServices(configuration);

var app = builder.Build();

// to be sure set the default url
app.Urls.Add("http://localhost:5000");

app.MapGet("/health", () => HttpStatusCode.OK);

app.MapGroup("/pokemon/")
    .MapGetPokemon()
    .MapGetPokemonTranslated();

app.Run();