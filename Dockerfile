FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy csproj and restore as distinct layers
COPY ["YenThanh.API.csproj", "./"]
RUN dotnet restore "./YenThanh.API.csproj"

# Copy everything else and build
COPY . .
RUN dotnet publish "YenThanh.API.csproj" -c Release -o /app/publish

# Build runtime image
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

# Expose port 80/8080 (Render uses 80 or PORT env var by default, ASP.NET Core 8 defaults to 8080)
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

ENTRYPOINT ["dotnet", "YenThanh.API.dll"]
