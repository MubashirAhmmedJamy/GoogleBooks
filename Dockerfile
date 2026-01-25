# -------- BUILD STAGE --------
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app

# Copy solution and project files
COPY *.slnx ./
COPY GoogleBooks/*.csproj ./GoogleBooks/

# Restore dependencies
RUN dotnet restore

# Copy everything else
COPY . .

# Publish app
RUN dotnet publish GoogleBooks/GoogleBooks.csproj \
    -c Release \
    -o /app/publish \
    --no-restore

# -------- RUNTIME STAGE --------
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app

COPY --from=build /app/publish .

EXPOSE 8080
ENTRYPOINT ["dotnet", "GoogleBooks.dll"]