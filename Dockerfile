FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY . .
RUN dotnet restore "Pokedex.sln"
RUN dotnet build "Pokedex.sln" -c Release
RUN dotnet test "Pokedex.sln"
RUN dotnet publish "src/Pokedex.Api/Pokedex.Api.csproj" -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app/publish .

# Use the default api url (localhost:5000)
EXPOSE 5000

ENTRYPOINT ["dotnet", "Pokedex.Api.dll"]