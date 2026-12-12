# Stap 1: bouwen met de volledige .NET SDK
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY WebApplication1/WebApplication1.csproj WebApplication1/
RUN dotnet restore WebApplication1/WebApplication1.csproj
COPY WebApplication1/ WebApplication1/
RUN dotnet publish WebApplication1/WebApplication1.csproj -c Release -o /out --no-restore /p:UseAppHost=false

# Stap 2: alleen de runtime, zonder SDK en broncode (kleiner en veiliger)
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
ENV ASPNETCORE_HTTP_PORTS=8080
COPY --from=build /out .
# Niet als root draaien
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "WebApplication1.dll"]
