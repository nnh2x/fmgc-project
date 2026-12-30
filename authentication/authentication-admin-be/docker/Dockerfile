FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY Authentication.sln ./
COPY src/Authentication.Domain/Authentication.Domain.csproj src/Authentication.Domain/
COPY src/Authentication.Application/Authentication.Application.csproj src/Authentication.Application/
COPY src/Authentication.Infrastructure/Authentication.Infrastructure.csproj src/Authentication.Infrastructure/
COPY src/Authentication.Api/Authentication.Api.csproj src/Authentication.Api/
RUN dotnet restore src/Authentication.Api/Authentication.Api.csproj
COPY src/ ./src/
RUN dotnet publish src/Authentication.Api/Authentication.Api.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
# Official aspnet images already ship non-root user "app" (APP_UID=1654)
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "Authentication.Api.dll"]
