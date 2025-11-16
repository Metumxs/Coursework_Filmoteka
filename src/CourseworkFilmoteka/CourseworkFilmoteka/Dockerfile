# See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

# This stage is used when running from VS in fast mode (Default for Debug configuration)
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
# EXPOSE 8081 # for https, but not needed for now

# This stage is used to build the service project
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

#  оп≥юЇмо .csproj з поточного context (де в≥н ≥ лежить) у кор≥нь /src
COPY ["CourseworkFilmoteka.csproj", "."]
# «апускаЇмо restore
RUN dotnet restore "./CourseworkFilmoteka.csproj"
#  оп≥юЇмо решту файл≥в
COPY . .
# WORKDIR -в /src
RUN dotnet build "./CourseworkFilmoteka.csproj" -c $BUILD_CONFIGURATION -o /app/build
# ---  ≤Ќ≈÷№ ¬»ѕ–ј¬Ћ≈ЌЌя ---

# This stage is used to publish the service project to be copied to the final stage
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./CourseworkFilmoteka.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# This stage is used in production or when running from VS in regular mode (Default when not using the Debug configuration)
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "CourseworkFilmoteka.dll"]