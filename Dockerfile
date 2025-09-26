# Build stage
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copy csproj and restore first to leverage Docker layer caching
COPY ["yr-kiosk-hardware-bridge/yr-kiosk-hardware-bridge.csproj", "yr-kiosk-hardware-bridge/"]
RUN dotnet restore "yr-kiosk-hardware-bridge/yr-kiosk-hardware-bridge.csproj"

# Copy the rest and publish
COPY . .
WORKDIR "/src/yr-kiosk-hardware-bridge"
RUN dotnet publish "./yr-kiosk-hardware-bridge.csproj" -c Release -o /app/out \
    -p:UseAppHost=false

# Runtime stage (small)
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app

# Listen on 8080 inside the container
ENV ASPNETCORE_URLS=http://+:8080

# Drop privileges (the .NET images define $APP_UID)
USER $APP_UID

# Copy published output
COPY --from=build /app/out ./

# Expose port for local runs (Compose, docker run). Not required by Kubernetes.
EXPOSE 8080

ENTRYPOINT ["dotnet", "yr-kiosk-hardware-bridge.dll"]