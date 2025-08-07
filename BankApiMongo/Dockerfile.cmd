# Stage 1: Build the .NET app
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Fix path to match actual project folder name
COPY ["BankApiMongo.csproj", "./"]
RUN dotnet restore "BankApiMongo.csproj"
COPY . .
RUN dotnet publish "BankApiMongo.csproj" -c Release -o /app/publish


# Stage 2: Runtime image
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

EXPOSE 5000
ENTRYPOINT ["dotnet", "BankApiMongo.dll"]
