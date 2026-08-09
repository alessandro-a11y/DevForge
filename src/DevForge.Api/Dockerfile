FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["DevForge.slnx", "."]
COPY ["src/DevForge.Api/DevForge.Api.csproj", "src/DevForge.Api/"]
COPY ["src/DevForge.Application/DevForge.Application.csproj", "src/DevForge.Application/"]
COPY ["src/DevForge.Domain/DevForge.Domain.csproj", "src/DevForge.Domain/"]
COPY ["src/DevForge.Infrastructure/DevForge.Infrastructure.csproj", "src/DevForge.Infrastructure/"]
COPY ["src/DevForge.SharedKernel/DevForge.SharedKernel.csproj", "src/DevForge.SharedKernel/"]

RUN dotnet restore "src/DevForge.Api/DevForge.Api.csproj"

COPY . .
WORKDIR /src/src/DevForge.Api
RUN dotnet build "DevForge.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "DevForge.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
EXPOSE 8080
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "DevForge.Api.dll"]