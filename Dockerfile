# Etapa 1: Compilación
FROM mcr.microsoft.com/dotnet/sdk:10.0-alpine AS build
WORKDIR /src

COPY ["src/InventarioApi.Api/InventarioApi.Api.csproj", "src/InventarioApi.Api/"]
COPY ["src/InventarioApi.Application/InventarioApi.Application.csproj", "src/InventarioApi.Application/"]
COPY ["src/InventarioApi.Domain/InventarioApi.Domain.csproj", "src/InventarioApi.Domain/"]
COPY ["src/InventarioApi.Infrastructure/InventarioApi.Infrastructure.csproj", "src/InventarioApi.Infrastructure/"]

RUN dotnet restore "src/InventarioApi.Api/InventarioApi.Api.csproj"

COPY . .
WORKDIR "/src/src/InventarioApi.Api"
RUN dotnet publish "InventarioApi.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Etapa 2: Ejecución
FROM mcr.microsoft.com/dotnet/aspnet:10.0-alpine AS final
WORKDIR /app
EXPOSE 8080

ENV DOTNET_GCServer=0

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "InventarioApi.Api.dll"]
