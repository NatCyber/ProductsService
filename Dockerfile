FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
RUN apt-get update && apt-get install -y curl && rm -rf /var/lib/apt/lists/*
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["src/Products.Api/Products.Api.csproj", "src/Products.Api/"]
COPY ["src/Products.Application/Products.Application.csproj", "src/Products.Application/"]
COPY ["src/Products.Domain/Products.Domain.csproj", "src/Products.Domain/"]
COPY ["src/Products.Infrastructure/Products.Infrastructure.csproj", "src/Products.Infrastructure/"]
RUN dotnet restore "src/Products.Api/Products.Api.csproj"
COPY . .
WORKDIR "/src/src/Products.Api"
RUN dotnet build "Products.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Products.Api.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Products.Api.dll"]
