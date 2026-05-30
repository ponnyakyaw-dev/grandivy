# Use the latest version of the .NET SDK
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

# Set the working directory in the container
WORKDIR /app

# Copy the project file and restore dependencies
COPY grandivyApi.csproj ./
RUN dotnet restore

# Copy the remaining files to the container
COPY . ./

# Publish the application
RUN dotnet publish grandivyApi.csproj -c Release -o out

# Build the runtime image
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime

# Install curl for health checks
RUN apt-get update && apt-get install -y curl && rm -rf /var/lib/apt/lists/*

# Set timezone
# ENV TZ=Asia/Yangon
# RUN ln -snf /usr/share/zoneinfo/$TZ /etc/localtime && echo $TZ > /etc/timezone

WORKDIR /app
COPY --from=build /app/out ./

# COPY --from=build /app/.env ./

EXPOSE 8080

ENTRYPOINT [ "dotnet", "grandivyApi.dll" ]