# Build the ASP.NET Core API
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Restore dependencies using the project files first for better Docker layer caching
COPY ["PresentationLayer/PresentationLayer/PresentationLayer.csproj", "PresentationLayer/PresentationLayer/"]
COPY ["BusinessLayer/BusinessLayer.csproj", "BusinessLayer/"]
COPY ["DataAccessLayer/DataAccessLayer.csproj", "DataAccessLayer/"]
COPY ["Shared/Shared.csproj", "Shared/"]

RUN dotnet restore "PresentationLayer/PresentationLayer/PresentationLayer.csproj"

# Copy the source and publish the API
COPY . .
WORKDIR /src/PresentationLayer/PresentationLayer
RUN dotnet publish "PresentationLayer.csproj" -c Release -o /app/publish --no-restore

# Run the published application
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

ENV ASPNETCORE_ENVIRONMENT=Production
EXPOSE 8080

COPY --from=build /app/publish .

# Render provides PORT at runtime; use 8080 locally when PORT is not set.
ENTRYPOINT ["sh", "-c", "dotnet PresentationLayer.dll --urls http://0.0.0.0:${PORT:-8080}"]
