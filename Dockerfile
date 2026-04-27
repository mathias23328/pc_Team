FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY ["Nueva carpeta (3).csproj", "./"]
RUN dotnet restore "./Nueva carpeta (3).csproj"

COPY . .
RUN dotnet publish "./Nueva carpeta (3).csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app

COPY --from=build /app/publish .

EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

ENTRYPOINT ["sh", "-c", "dotnet 'Nueva carpeta (3).dll' --urls http://+:${PORT:-8080}"]