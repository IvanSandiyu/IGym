# Build stage
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY IGym.sln .
COPY IGym.Domain/IGym.Domain.csproj IGym.Domain/
COPY IGym.Application/IGym.Application.csproj IGym.Application/
COPY IGym.Infrastructure/IGym.Infrastructure.csproj IGym.Infrastructure/
COPY IGym.Api/IGym.Api.csproj IGym.Api/
RUN dotnet restore IGym.Api/IGym.Api.csproj
COPY . .
RUN dotnet publish IGym.Api/IGym.Api.csproj -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production
EXPOSE 8080
ENTRYPOINT ["dotnet", "IGym.Api.dll"]