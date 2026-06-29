FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY src/SecureJwtApi/SecureJwtApi.csproj src/SecureJwtApi/
RUN dotnet restore src/SecureJwtApi/SecureJwtApi.csproj

COPY . .
RUN dotnet publish src/SecureJwtApi/SecureJwtApi.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "SecureJwtApi.dll"]
