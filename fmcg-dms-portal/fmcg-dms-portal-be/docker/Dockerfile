FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY FmcgDms.sln ./
COPY src/FmcgDms.Domain/FmcgDms.Domain.csproj src/FmcgDms.Domain/
COPY src/FmcgDms.Application/FmcgDms.Application.csproj src/FmcgDms.Application/
COPY src/FmcgDms.Infrastructure/FmcgDms.Infrastructure.csproj src/FmcgDms.Infrastructure/
COPY src/FmcgDms.Api/FmcgDms.Api.csproj src/FmcgDms.Api/
RUN dotnet restore src/FmcgDms.Api/FmcgDms.Api.csproj
COPY src/ ./src/
RUN dotnet publish src/FmcgDms.Api/FmcgDms.Api.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
USER $APP_UID
EXPOSE 8081
ENV ASPNETCORE_URLS=http://+:8081
ENTRYPOINT ["dotnet", "FmcgDms.Api.dll"]
