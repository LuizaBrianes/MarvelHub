
# Etapa 1: Compilação
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

# Copiar o projeto
COPY ["MarvelHub.API/MarvelHub.API.csproj", "MarvelHub.API/"]

# Restaurar dependências
RUN dotnet restore "MarvelHub.API/MarvelHub.API.csproj"

# Copiar os demais arquivos
COPY . .

# Compilar e publicar
WORKDIR /src/MarvelHub.API

RUN dotnet publish "MarvelHub.API.csproj" \
    -c Release \
    -o /app/publish \
    /p:UseAppHost=false

# Etapa 2: Executar a API
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final

WORKDIR /app

COPY --from=build /app/publish .

# Porta utilizada pelo Render
ENV ASPNETCORE_URLS=http://+:10000

EXPOSE 10000

ENTRYPOINT ["dotnet", "MarvelHub.API.dll"]
