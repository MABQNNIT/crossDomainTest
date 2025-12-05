FROM starplatform.azurecr.io/star-dotnet10-sdk-debug:2026.1.6 AS sdk-base
# Args for the stage
ARG Starplatform_Nuget_Apikey
ARG BUILD_CONFIG=Release
ARG HUSKY=0

# Copy over the NuGet.Config file and the csproj files
COPY ["NuGet.Config", "."]
COPY ["Star.CrossDomainTest.Migrations.Runner/Star.CrossDomainTest.Migrations.Runner.csproj", "Star.CrossDomainTest.Migrations.Runner/"]
COPY ["Star.CrossDomainTest.Migrations/Star.CrossDomainTest.Migrations.csproj", "Star.CrossDomainTest.Migrations/"]
COPY ["Star.CrossDomainTest.DomainModel/Star.CrossDomainTest.DomainModel.csproj", "Star.CrossDomainTest.DomainModel/"]
COPY ["Star.CrossDomainTest.CodeLists/Star.CrossDomainTest.CodeLists.csproj", "Star.CrossDomainTest.CodeLists/"]

# Restore the NuGet packages
RUN dotnet restore "Star.CrossDomainTest.Migrations.Runner/Star.CrossDomainTest.Migrations.Runner.csproj"

FROM sdk-base as debug
# Args for the stage
ARG Starplatform_Nuget_Apikey
ARG BUILD_CONFIG=Release
ARG HUSKY=0
ARG AWAIT_FOR_DEBUGGER=0

# Create the app directory in the image
RUN mkdir -p /app

# Environment variables for the stage
ENV Starplatform_Nuget_Apikey=${Starplatform_Nuget_Apikey}
ENV BUILD_CONFIG=${BUILD_CONFIG}
ENV HUSKY=${HUSKY}
ENV DOTNET_WATCH_RESTART_ON_RUDE_EDIT=true
ENV DOTNET_USE_POLLING_FILE_WATCHER=false
ENV AWAIT_FOR_DEBUGGER=${AWAIT_FOR_DEBUGGER}

# Copy the rest of the source code
COPY . .

CMD ["dotnet", "watch", "run", "--no-hot-reload", "--property", "WarningLevel=0", "--no-launch-profile", "--project", "Star.CrossDomainTest.Migrations.Runner/Star.CrossDomainTest.Migrations.Runner.csproj"]

FROM starplatform.azurecr.io/star-dotnet10-aspnet:2026.1.6 AS app-base

FROM sdk-base as publish
# Args for the stage
ARG BUILD_CONFIG=Release

# Copy the rest of the source code
COPY . .

ENV SkipStarFoundationClientApiGeneration="true"
RUN dotnet publish "./Star.CrossDomainTest.Migrations.Runner/Star.CrossDomainTest.Migrations.Runner.csproj" -c "${BUILD_CONFIG}" -o /app/publish /p:UseAppHost=false -property:SolutionDir="/src/"

FROM app-base AS debugrelease
ARG AWAIT_FOR_DEBUGGER=0
ENV AWAIT_FOR_DEBUGGER=${AWAIT_FOR_DEBUGGER}
USER root
RUN apk add curl
RUN curl -sSL https://aka.ms/getvsdbgsh | /bin/sh /dev/stdin -v latest -l /vsdbg

USER 1000
COPY --from=publish /app/publish .

ENTRYPOINT ["dotnet", "Star.CrossDomainTest.Migrations.Runner.dll", "--no-launch-profile"]

FROM app-base AS final

COPY --from=publish /app/publish .

ENTRYPOINT ["dotnet", "Star.CrossDomainTest.Migrations.Runner.dll"]