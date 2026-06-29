FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY src/VulnerableJwtApi/VulnerableJwtApi.csproj src/VulnerableJwtApi/
RUN dotnet restore src/VulnerableJwtApi/VulnerableJwtApi.csproj

COPY . .
RUN dotnet publish src/VulnerableJwtApi/VulnerableJwtApi.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "VulnerableJwtApi.dll"]
