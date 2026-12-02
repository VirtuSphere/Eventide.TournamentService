FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY . .
RUN dotnet restore "TournamentService/TournamentService.WebHost/TournamentService.WebHost.csproj"
RUN dotnet publish "TournamentService/TournamentService.WebHost/TournamentService.WebHost.csproj" \
    --configuration Release \
    --output /app/publish \
    --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_ENVIRONMENT=Production \
    Database__Provider=SQLite \
    ConnectionStrings__ApplicationDbContext="Data Source=/tmp/tournamentservice.db"

EXPOSE 8080
USER $APP_UID
ENTRYPOINT ["sh", "-c", "exec dotnet TournamentService.WebHost.dll --urls http://0.0.0.0:${PORT:-8080}"]
