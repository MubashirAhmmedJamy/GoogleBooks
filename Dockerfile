# -------- BUILD STAGE --------
# Use the .NET 10.0 SDK image (Ubuntu is now the default base in .NET 10)
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /app


# Disable SSL verification for NuGet (Temporary fix)
ENV DOTNET_SYSTEM_NET_HTTP_USESOCKETSHTTPHANDLER=0

# Copy solution and project files
# .NET 10 SDK understands the .slnx format
COPY *.slnx ./
COPY GoogleBooks/*.csproj ./GoogleBooks/

# Restore dependencies using the solution file
RUN dotnet restore

# Copy everything else
COPY . .

# Publish app
RUN dotnet publish GoogleBooks/GoogleBooks.csproj \
    -c Release \
    -o /app/publish \
    --no-restore

# -------- RUNTIME STAGE --------
# Use the lighter .NET 10.0 ASPNET runtime image
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app

COPY --from=build /app/publish .

EXPOSE 8080
ENTRYPOINT ["dotnet", "GoogleBooks.dll"]
