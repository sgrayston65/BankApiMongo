# this stage is used when running from VS in fast mode (Default for Debug configuration)
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081


# build the service project
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["BankApiMongo/BankApiMongo.csproj", "BankApiMongo/"]
RUN dotnet restore "./BankApiMongo/BankApiMongo.csproj"
COPY . .
WORKDIR "/src/BankApiMongo"
RUN dotnet build "./BankApiMongo.csproj" -c $BUILD_CONFIGURATION -o /app/build

# publish the service project to be copied to the final stage
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./BankApiMongo.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# used in production or when running from VS in regular mode (Default when not using the Debug configuration)
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "BankApiMongo.dll"]