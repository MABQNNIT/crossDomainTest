# FROM starplatform.azurecr.io/star-dotnet-sdk:1.0.1 AS build
FROM mcr.microsoft.com/playwright/dotnet:v1.52.0-jammy AS build

# Install .NET 9 SDK
RUN wget https://packages.microsoft.com/config/ubuntu/22.04/packages-microsoft-prod.deb -O packages-microsoft-prod.deb \
    && dpkg -i packages-microsoft-prod.deb \
    && rm packages-microsoft-prod.deb \
    && apt-get update \
    && apt-get install -y dotnet-sdk-9.0 curl

# Ensure .NET 9 is used by default
ENV DOTNET_ROOT=/usr/share/dotnet
ENV PATH="/usr/share/dotnet:${PATH}"

# Verify .NET version (optional - can be removed in production)
RUN dotnet --version

ARG Starplatform_Nuget_Apikey
ARG BUILD_CONFIG=Release

COPY ["NuGet.Config", "."]
COPY ["Star.CrossDomainTest.Tests/Star.CrossDomainTest.Tests.csproj", "Star.CrossDomainTest.Tests/"]
COPY ["Star.CrossDomainTest.Analysis/Star.CrossDomainTest.Analysis.csproj", "Star.CrossDomainTest.Analysis/"]
COPY ["Star.CrossDomainTest.CodeGenerator/Star.CrossDomainTest.CodeGenerator.csproj", "Star.CrossDomainTest.CodeGenerator/"]
COPY ["Star.CrossDomainTest.Infrastructure/Star.CrossDomainTest.Infrastructure.csproj", "Star.CrossDomainTest.Infrastructure/"]

# Restore the NuGet packages using .NET 9 explicitly
RUN /usr/share/dotnet/dotnet restore "Star.CrossDomainTest.Tests/Star.CrossDomainTest.Tests.csproj"

# Copy the rest of the source code
COPY . .

ENV SkipStarFoundationClientApiGeneration="true"

# Use .NET 9 explicitly for publish
RUN /usr/share/dotnet/dotnet publish "Star.CrossDomainTest.Tests/Star.CrossDomainTest.Tests.csproj" -c ${BUILD_CONFIG} -o /app /p:UseAppHost=false

WORKDIR /app

# Star.CrossDomainTest.Tests.EksterneData.EventPublishing.CascadingEventsTest
# Star.CrossDomainTest.Tests.DFDG.Borgerindsats.BorgerindsatsSmokeTest
# Star.CrossDomainTest.Tests.DFDG.VisiteringOgStatus.VisiteringOgStatusSmokeTest.CreateIllnessRegistration
# Star.CrossDomainTest.Tests.EksterneData.EventPublishing.PublishBorgerstamdataOpdateretEvent_WithAddressChange_ExpectAdressUpdatedAtPersonsCV
# Star.CrossDomainTest.Tests.EksterneData.EventPublishing.PublishingEventForAddressUpdatedTest.PublishBorgerstamdataOpdateretEvent_WithAddressChange_ExpectAdressUpdatedAtPersonsCV
# ENTRYPOINT ["dotnet", "test", "Star.CrossDomainTest.Tests.dll", "--logger", "trx;logfilename=testResults.trx", "--results-directory", "/app/test-results", "--filter", "Star.CrossDomainTest.Tests.DFDG.VisiteringOgStatus.VisiteringOgStatusSmokeTest.VisiteringOgStatusSimpleTest" ]

FROM build as debugrelease