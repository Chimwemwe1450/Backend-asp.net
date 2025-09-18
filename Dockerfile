# ----------------------
# Stage 1: Build
# ----------------------
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy csproj and restore dependencies
COPY Backend.csproj ./
RUN dotnet restore Backend.csproj

# Copy all other files
COPY . ./

# Publish the app
RUN dotnet publish Backend.csproj -c Release -o /app

# ----------------------
# Stage 2: Runtime
# ----------------------
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app

# Copy the published output
COPY --from=build /app .

# Expose port 3000 so Docker knows the container listens on this port
EXPOSE 3000

# Run the app
ENTRYPOINT ["dotnet", "Backend.dll"]
