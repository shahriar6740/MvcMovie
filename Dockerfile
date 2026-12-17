# ---------- Build stage: full .NET SDK, compiles and publishes the app ----------
FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src

# Restore first (cached as its own layer until the .csproj changes)
COPY MvcMovie.csproj .
RUN dotnet restore

COPY . .
RUN dotnet publish -c Release -o /app/publish --no-restore

# ---------- Runtime stage: only the ASP.NET Core runtime + published output ----------
FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS final
WORKDIR /app

# The SQLite database lives in /app/data (a Docker volume, see compose.yaml).
# The app runs as the non-root "app" user ($APP_UID), so that user must own the folder,
# otherwise SQLite fails with "unable to open database file".
RUN mkdir -p /app/data && chown $APP_UID /app/data

COPY --from=build /app/publish .

USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "MvcMovie.dll"]
