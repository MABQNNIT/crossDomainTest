FROM starplatform.azurecr.io/star-dotnet9-sdk:2025.2.8 AS build

ARG Starplatform_Nuget_Apikey
ARG BUILD_CONFIG=Release

COPY ["NuGet.Config", "."]
COPY ["Star.CrossDomainTest.Poc1/Star.CrossDomainTest.Poc1.csproj", "Star.CrossDomainTest.Poc1/"] 

# Restore the NuGet packages
RUN dotnet restore "Star.CrossDomainTest.Poc1/Star.CrossDomainTest.Poc1.csproj"

# Copy the rest of the source code
COPY . .

ENV SkipStarFoundationClientApiGeneration="true"

RUN dotnet publish "Star.CrossDomainTest.Poc1/Star.CrossDomainTest.Poc1.csproj" -c ${BUILD_CONFIG} -o /app /p:UseAppHost=false

WORKDIR /app

ENTRYPOINT ["dotnet", "test", "Star.CrossDomainTest.Poc1.dll", "--logger", "trx;logfilename=testResults.trx", "--results-directory", "/app/test-results" ]