# Stage 1: Build ASP.NET Core 10 API
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY SupportAPI.csproj ./
RUN dotnet restore SupportAPI.csproj

COPY . ./
RUN dotnet publish SupportAPI.csproj -c Release -o /app/publish --no-restore

# Stage 2: Runtime image
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

COPY --from=build /app/publish ./

EXPOSE 5273

CMD ["sh", "-c", "ASPNETCORE_URLS=http://+:${PORT:-5273} dotnet SupportAPI.dll"]
