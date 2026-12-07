# syntax=docker/dockerfile:1

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Salin project file lebih dahulu agar layer restore dapat di-cache.
COPY backend/src/TaskManagement.Domain/TaskManagement.Domain.csproj backend/src/TaskManagement.Domain/
COPY backend/src/TaskManagement.Application/TaskManagement.Application.csproj backend/src/TaskManagement.Application/
COPY backend/src/TaskManagement.Infrastructure/TaskManagement.Infrastructure.csproj backend/src/TaskManagement.Infrastructure/
COPY backend/src/TaskManagement.Api/TaskManagement.Api.csproj backend/src/TaskManagement.Api/

RUN dotnet restore backend/src/TaskManagement.Api/TaskManagement.Api.csproj

COPY backend/src/ backend/src/

RUN dotnet publish backend/src/TaskManagement.Api/TaskManagement.Api.csproj \
    -c Release \
    -o /app/publish \
    --no-restore \
    /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:8080 \
    ASPNETCORE_ENVIRONMENT=Production \
    DOTNET_RUNNING_IN_CONTAINER=true

COPY --from=build /app/publish .
USER app
EXPOSE 8080

ENTRYPOINT ["dotnet", "TaskManagement.Api.dll"]
