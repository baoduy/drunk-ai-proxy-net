FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["DKNet.AiProxy/DKNet.AiProxy.csproj", "DKNet.AiProxy/"]
RUN dotnet restore "DKNet.AiProxy/DKNet.AiProxy.csproj"
COPY . .
WORKDIR "/src/DKNet.AiProxy"
RUN dotnet build "./DKNet.AiProxy.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./DKNet.AiProxy.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "DKNet.AiProxy.dll"]
