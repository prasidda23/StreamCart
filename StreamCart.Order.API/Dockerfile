#See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER app
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["StreamCart.Order.API/StreamCart.Order.API.csproj", "StreamCart.Order.API/"]
COPY ["StreamCart.Application/StreamCart.Application.csproj", "StreamCart.Application/"]
COPY ["StreamCart.Core/StreamCart.Core.csproj", "StreamCart.Core/"]
COPY ["StreamCart.Infrastructure/StreamCart.Infrastructure.csproj", "StreamCart.Infrastructure/"]
RUN dotnet restore "./StreamCart.Order.API/./StreamCart.Order.API.csproj"
COPY . .
WORKDIR "/src/StreamCart.Order.API"
RUN dotnet build "./StreamCart.Order.API.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./StreamCart.Order.API.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "StreamCart.Order.API.dll"]

# Globalization settings
ENV DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=false
ENV LANG=en_US.UTF-8
ENV LC_ALL=en_US.UTF-8

# Switch to root to install ICU
USER root
RUN apt-get update && \
    apt-get install -y --no-install-recommends \
        libicu-dev \
    && rm -rf /var/lib/apt/lists/*

# Switch back to non-root user
USER app
