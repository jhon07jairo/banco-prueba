# Etapa 1: build
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copiar los archivos de proyecto
COPY ["BancoApi/BancoApi.csproj", "BancoApi/"]
COPY ["BancoApi.Application/BancoApi.Application.csproj", "BancoApi.Application/"]
COPY ["BancoApi.Domain/BancoApi.Domain.csproj", "BancoApi.Domain/"]
COPY ["BancoApi.Infrastructure/BancoApi.Infrastructure.csproj", "BancoApi.Infrastructure/"]

RUN dotnet restore "BancoApi/BancoApi.csproj"

COPY . .
WORKDIR "/src/BancoApi"
RUN dotnet publish "BancoApi.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Etapa 2: runtime
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "BancoApi.dll"]
