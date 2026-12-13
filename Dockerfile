FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copia apenas os .csproj primeiro para aproveitar cache de layers no restore
COPY ["ArpaBackendChallenge.slnx", "./"]
COPY ["src/ArpaBackendChallenge.Domain/ArpaBackendChallenge.Domain.csproj", "src/ArpaBackendChallenge.Domain/"]
COPY ["src/ArpaBackendChallenge.Application/ArpaBackendChallenge.Application.csproj", "src/ArpaBackendChallenge.Application/"]
COPY ["src/ArpaBackendChallenge.Infrastructure/ArpaBackendChallenge.Infrastructure.csproj", "src/ArpaBackendChallenge.Infrastructure/"]
COPY ["src/ArpaBackendChallenge.Api/ArpaBackendChallenge.Api.csproj", "src/ArpaBackendChallenge.Api/"]
COPY ["tests/ArpaBackendChallenge.Tests/ArpaBackendChallenge.Tests.csproj", "tests/ArpaBackendChallenge.Tests/"]

RUN dotnet restore

# Copia o restante código e publica em Release
COPY . .
WORKDIR /src/src/ArpaBackendChallenge.Api
RUN dotnet publish -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "ArpaBackendChallenge.Api.dll"]
