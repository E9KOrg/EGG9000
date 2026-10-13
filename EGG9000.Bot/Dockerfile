FROM mcr.microsoft.com/dotnet/aspnet:11.0.0-rc.1 AS base
WORKDIR /app

USER app

FROM mcr.microsoft.com/dotnet/sdk:11.0.100-rc.1 AS publish
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["nuget.config", "Directory.Build.props", "./"]
COPY ["EGG9000.Bot/EGG9000.Bot.csproj", "EGG9000.Bot/"]
COPY ["EGG9000.Common/EGG9000.Common.csproj", "EGG9000.Common/"]
COPY ["EGG9000.Analyzers/EGG9000.Analyzers.csproj", "EGG9000.Analyzers/"]
RUN dotnet restore "./EGG9000.Bot/EGG9000.Bot.csproj"
COPY . .
ARG GIT_MESSAGE="Docker build"
ARG GIT_HASH="unknown"
ARG GIT_AUTHOR="Docker"
ARG GIT_TIMESTAMP="0"
ARG GIT_BRANCH=""
ARG GIT_REMOTE=""
ARG GIT_EMAIL=""
RUN printf 'hash=%s\nauthor=%s\nemail=%s\ntimestamp=%s\nsubject=%s\nbranch=%s\nremote=%s\n' \
    "$GIT_HASH" "$GIT_AUTHOR" "$GIT_EMAIL" "$GIT_TIMESTAMP" "$GIT_MESSAGE" "$GIT_BRANCH" "$GIT_REMOTE" \
    > /src/EGG9000.Bot/version.txt
ENV DOCKER_BUILD=true
WORKDIR "/src/EGG9000.Bot"
RUN dotnet publish "./EGG9000.Bot.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false --no-restore

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "EGG9000.Bot.dll"]