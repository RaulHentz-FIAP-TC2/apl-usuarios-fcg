# syntax=docker/dockerfile:1
#
# Build context esperado: Apps/ (raiz da solution), conforme configurado em
# fcg-infra/docker-compose.yml (context: ../apl-usuarios-fcg/Apps).

# ---------- Etapa de build ----------
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY FcgUsuarios.sln ./
COPY src/FcgUsuarios.Domain/*.csproj src/FcgUsuarios.Domain/
COPY src/FcgUsuarios.Application/*.csproj src/FcgUsuarios.Application/
COPY src/FcgUsuarios.Infrastructure/*.csproj src/FcgUsuarios.Infrastructure/
COPY src/FcgUsuarios.Api/*.csproj src/FcgUsuarios.Api/
COPY tests/FcgUsuarios.UnitTests/*.csproj tests/FcgUsuarios.UnitTests/

RUN dotnet restore src/FcgUsuarios.Api/FcgUsuarios.Api.csproj

COPY . .

RUN dotnet publish src/FcgUsuarios.Api/FcgUsuarios.Api.csproj -c Release -o /app/publish --no-restore

# ---------- Etapa final (runtime) ----------
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

USER app

ENTRYPOINT ["dotnet", "FcgUsuarios.Api.dll"]
