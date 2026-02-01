FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081


FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Task4/Task4.csproj", "Task4/"]
COPY ["Task4.Application/Task4.Application.csproj", "Task4.Application/"]
COPY ["Task4.Domain/Task4.Domain.csproj", "Task4.Domain/"]
COPY ["Task4.Infrastructure/Task4.Infrastructure.csproj", "Task4.Infrastructure/"]
COPY ["Task4.Persistence/Task4.Persistence.csproj", "Task4.Persistence/"]
RUN dotnet restore "./Task4/Task4.csproj"
COPY . .
WORKDIR "/src/Task4"
RUN dotnet build "./Task4.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./Task4.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Task4.dll"]