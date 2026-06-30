# Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ElectronicsStore.sln ./
COPY src/ElectronicsStore.Domain/ElectronicsStore.Domain.csproj src/ElectronicsStore.Domain/
COPY src/ElectronicsStore.Application/ElectronicsStore.Application.csproj src/ElectronicsStore.Application/
COPY src/ElectronicsStore.Infrastructure/ElectronicsStore.Infrastructure.csproj src/ElectronicsStore.Infrastructure/
COPY src/ElectronicsStore.Api/ElectronicsStore.Api.csproj src/ElectronicsStore.Api/

RUN dotnet restore src/ElectronicsStore.Api/ElectronicsStore.Api.csproj

COPY src/ src/
RUN dotnet publish src/ElectronicsStore.Api/ElectronicsStore.Api.csproj -c Release -o /app/publish --no-restore

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
ENTRYPOINT ["dotnet", "ElectronicsStore.Api.dll"]
