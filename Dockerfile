# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy csproj and restore dependencies
COPY ["src/FoodStack.Produtos.Api/FoodStack.Produtos.Api.csproj", "src/FoodStack.Produtos.Api/"]
RUN dotnet restore "src/FoodStack.Produtos.Api/FoodStack.Produtos.Api.csproj"

# Copy everything else and build
COPY . .
WORKDIR "/src/src/FoodStack.Produtos.Api"
RUN dotnet build "FoodStack.Produtos.Api.csproj" -c Release -o /app/build

# Publish stage
FROM build AS publish
RUN dotnet publish "FoodStack.Produtos.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=publish /app/publish .

# Expose port
EXPOSE 8080

# Set environment variable for ASP.NET Core
ENV ASPNETCORE_URLS=http://+:8080

ENTRYPOINT ["dotnet", "FoodStack.Produtos.Api.dll"]
