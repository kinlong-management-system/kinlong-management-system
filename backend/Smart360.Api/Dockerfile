FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY backend/Smart360.Api/Smart360.Api.csproj backend/Smart360.Api/
RUN dotnet restore backend/Smart360.Api/Smart360.Api.csproj

COPY backend/Smart360.Api/ backend/Smart360.Api/
WORKDIR /src/backend/Smart360.Api
RUN dotnet publish Smart360.Api.csproj --configuration Release --no-restore --output /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:10000
EXPOSE 10000
ENTRYPOINT ["dotnet", "Smart360.Api.dll"]
