FROM mcr.microsoft.com/dotnet/sdk:10.0
WORKDIR /app
COPY . .
RUN dotnet build "Pokedex.sln"
RUN dotnet test "Pokedex.sln"
RUN dotnet publish "src/Pokedex.Api/Pokedex.Api.csproj" -o /publish
ENTRYPOINT ["dotnet", "publish/Pokedex.Api.dll"]
