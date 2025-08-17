# Use the official .NET 8.0 runtime as base image
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

# Use the .NET 8.0 SDK for building
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["FoodprintEstimator/FoodprintEstimator.csproj", "FoodprintEstimator/"]
RUN dotnet restore "FoodprintEstimator/FoodprintEstimator.csproj"
COPY . .
WORKDIR "/src/FoodprintEstimator"
RUN dotnet build "FoodprintEstimator.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "FoodprintEstimator.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "FoodprintEstimator.dll"]
