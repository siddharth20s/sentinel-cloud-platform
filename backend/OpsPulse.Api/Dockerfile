FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["backend/OpsPulse.Api/OpsPulse.Api.csproj", "backend/OpsPulse.Api/"]
COPY ["backend/OpsPulse.Application/OpsPulse.Application.csproj", "backend/OpsPulse.Application/"]
COPY ["backend/OpsPulse.Domain/OpsPulse.Domain.csproj", "backend/OpsPulse.Domain/"]
COPY ["backend/OpsPulse.Infrastructure/OpsPulse.Infrastructure.csproj", "backend/OpsPulse.Infrastructure/"]

RUN dotnet restore "backend/OpsPulse.Api/OpsPulse.Api.csproj"

COPY . .
WORKDIR /src/backend/OpsPulse.Api

RUN dotnet publish "OpsPulse.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "OpsPulse.Api.dll"]
