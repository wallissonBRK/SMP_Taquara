# Etapa Base: Usando imagem Windows para ASP.NET Core Runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0-windowsservercore-ltsc2022 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

# Etapa Build: Usando imagem Windows para .NET SDK
FROM mcr.microsoft.com/dotnet/sdk:8.0-windowsservercore-ltsc2022 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["PrinterService/PrinterService.csproj", "PrinterService/"]
RUN dotnet restore "./PrinterService/PrinterService.csproj"
COPY . .
WORKDIR "/src/PrinterService"
RUN dotnet build "./PrinterService.csproj" -c %BUILD_CONFIGURATION% -o /app/build

# Etapa Publish: Publicando os artefatos da aplicação
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./PrinterService.csproj" -c %BUILD_CONFIGURATION% -o /app/publish /p:UseAppHost=false

# Etapa Final: Configuração para execução
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "PrinterService.dll"]
