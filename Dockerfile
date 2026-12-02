FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY global.json MenuPicante.sln ./
COPY src/MenuPicante.Dominio/MenuPicante.Dominio.csproj src/MenuPicante.Dominio/
COPY src/MenuPicante.Api/MenuPicante.Api.csproj src/MenuPicante.Api/
RUN dotnet restore src/MenuPicante.Api/MenuPicante.Api.csproj
COPY src/ src/
RUN dotnet publish src/MenuPicante.Api/MenuPicante.Api.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app .
ARG APP_VERSION=local
ENV APP_VERSION=$APP_VERSION \
    ASPNETCORE_URLS=http://+:8000
EXPOSE 8000
USER app
ENTRYPOINT ["dotnet", "MenuPicante.Api.dll"]
