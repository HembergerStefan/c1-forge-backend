FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["C1ForgeBackend.Api/C1ForgeBackend.Api.csproj", "C1ForgeBackend.Api/"]
RUN dotnet restore "C1ForgeBackend.Api/C1ForgeBackend.Api.csproj"
COPY . .
WORKDIR "/src/C1ForgeBackend.Api"
RUN dotnet build "./C1ForgeBackend.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./C1ForgeBackend.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "C1ForgeBackend.Api.dll"]
