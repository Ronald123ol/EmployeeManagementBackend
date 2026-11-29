# Stage 1: Compilación y Publicación (.NET 10 SDK)
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["EmployeeManagement.sln", "./"]
COPY ["nuget.config", "./"]
COPY ["src/Core/Domain/Domain.csproj", "src/Core/Domain/"]
COPY ["src/Core/Application/Application.csproj", "src/Core/Application/"]
COPY ["src/Infrastructure/Infrastructure/Infrastructure.csproj", "src/Infrastructure/Infrastructure/"]
COPY ["src/Presentation/Api/Api.csproj", "src/Presentation/Api/"]
COPY ["tests/UnitTests/UnitTests.csproj", "tests/UnitTests/"]

RUN dotnet restore "src/Presentation/Api/Api.csproj"

COPY ["src/", "src/"]
RUN dotnet publish "src/Presentation/Api/Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Stage 2: Ejecución ligera (ASP.NET Core Runtime .NET 10)
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
EXPOSE 8080

ENV ASPNETCORE_URLS=http://+:8080

COPY --from=build /app/publish .
USER $APP_UID
ENTRYPOINT ["dotnet", "EmployeeManagement.Api.dll"]
