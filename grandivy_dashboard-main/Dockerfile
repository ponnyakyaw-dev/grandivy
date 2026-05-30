FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base

# Install curl for health checks
RUN apt-get update && apt-get install -y curl && rm -rf /var/lib/apt/lists/*

# Set timezone to Myanmar
ENV TZ=Asia/Yangon
RUN ln -snf /usr/share/zoneinfo/$TZ /etc/localtime && echo $TZ > /etc/timezone

WORKDIR /app

EXPOSE 443
ENV ASPNETCORE_URLS=http://+:443


FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["Grandivydashboard.csproj", "."]
RUN dotnet restore "Grandivydashboard.csproj"
COPY . .
RUN dotnet build "Grandivydashboard.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Grandivydashboard.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Grandivydashboard.dll"]
