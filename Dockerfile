FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build

WORKDIR /src

COPY Directory.Build.props ./
COPY BPCalculator/BPCalculator.csproj BPCalculator/

RUN dotnet restore BPCalculator/BPCalculator.csproj

COPY BPCalculator/ BPCalculator/

RUN dotnet publish BPCalculator/BPCalculator.csproj \
    --configuration Release \
    --output /app/publish \
    --no-restore \
    /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:9.0-noble AS runtime

USER root

RUN apt-get update \
    && apt-get upgrade -y \
    && rm -rf /var/lib/apt/lists/*

WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production

EXPOSE 8080

USER 1654

ENTRYPOINT ["dotnet", "BPCalculator.dll"]
