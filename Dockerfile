FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY luna2.csproj ./
RUN dotnet restore luna2.csproj

COPY . .
RUN dotnet publish luna2.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "luna2.dll"]