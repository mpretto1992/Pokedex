# Pokedex

**Pokedex** is a solution that exposes a simple API to retrieve basic
information about Pokémon.\
It is built with `C# .NET 10` and uses the .NET Minimal API approach.

## Structure

-   `Pokedex.Api`: contains all the logic to create and run the API
-   `Pokedex.Api.Tests`: contains the unit test suite for the API

## Endpoints

The API uses the default URL: http://localhost:5000.

The following endpoints are available:

-   `/pokemon/{pokemonName}`: returns the main Pokémon information,
    including name, description, habitat, and whether it is legendary
-   `/pokemon/translated/{pokemonName}`: returns the same information as
    the previous endpoint, but with a translated description:
    -   **Yoda mode** if the Pokémon is legendary or has a cave habitat
    -   **Shakespeare mode** if the Pokémon does not meet the previous
      conditions
    -   The default description if neither Yoda nor Shakespeare
      translations are available

All endpoints return the following responses:
- `200 OK` + *Pokémon information* if the Pokémon is found
- `404 Not Found` if the Pokémon is not found
- `500 Internal Server Error` if an error occurs (infrastructure or
other issues)

## How to run?

### Using a local environment

1.  Make sure you have the .NET SDK installed on your machine
2.  Open a terminal and navigate to the repository root (where
    `Pokedex.sln` is located)
3.  Run the following commands:
  -   `dotnet restore "Pokedex.sln"` → restore packages
  -   `dotnet build "Pokedex.sln"` → build the solution
  -   `dotnet test "Pokedex.sln"` → run the test suite
  -   `dotnet publish "src/Pokedex.Api/Pokedex.Api.csproj" -o publish`
      → publish the main app
  -   `dotnet run --project src/Pokedex.Api` → run the project

### Using Docker

1.  Make sure Docker is installed and running on your machine
2.  Open a terminal and navigate to the repository root (where
    `Pokedex.sln` is located)
3.  Run the following commands:
  -   `docker build -t pokedex-api .` → build the container using the
      Dockerfile
  -   `docker run -p 5000:5000 pokedex-api` → run the container

## Other notes

-   API responses are mapped to a simplified description to avoid
    exposing diagnostic or internal details from the underlying Pokémon
    API
-   The response returned by `/pokemon/translated/{pokemonName}` has the
    following format:

``` json
{
  "pokemonResponse": { /* Pokémon information */ },
  "isTranslated": true
}
```

This design is used to: 
- Indicate whether the Pokémon description has
been translated
- Simplify dependency injection and properly register endpoint handlers
