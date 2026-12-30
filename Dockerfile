FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["ThesisAdvisory.Api.csproj", "./"]
RUN dotnet restore "./ThesisAdvisory.Api.csproj"
COPY . .
RUN dotnet publish "./ThesisAdvisory.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
EXPOSE 8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "ThesisAdvisory.Api.dll"]