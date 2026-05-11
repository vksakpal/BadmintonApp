FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["src/BadmintonApp.API/BadmintonApp.API.csproj", "src/BadmintonApp.API/"]
COPY ["src/BadmintonApp.Application/BadmintonApp.Application.csproj", "src/BadmintonApp.Application/"]
COPY ["src/BadmintonApp.Domain/BadmintonApp.Domain.csproj", "src/BadmintonApp.Domain/"]
COPY ["src/BadmintonApp.Infrastructure/BadmintonApp.Infrastructure.csproj", "src/BadmintonApp.Infrastructure/"]
RUN dotnet restore "src/BadmintonApp.API/BadmintonApp.API.csproj"

COPY . .
RUN dotnet publish "src/BadmintonApp.API/BadmintonApp.API.csproj" -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
EXPOSE 8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "BadmintonApp.API.dll"]
