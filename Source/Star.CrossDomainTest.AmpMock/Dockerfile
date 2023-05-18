#See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/runtime:7.0 AS base
WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:7.0 AS build
WORKDIR /src
COPY ["NuGet.Config", "."]
COPY ["Star.CrossDomainTest.AmpMock/Star.CrossDomainTest.AmpMock.csproj", "Star.CrossDomainTest.AmpMock/"]
RUN dotnet restore "Star.CrossDomainTest.AmpMock/Star.CrossDomainTest.AmpMock.csproj"
COPY . .
WORKDIR "/src/Star.CrossDomainTest.AmpMock"
RUN dotnet build "Star.CrossDomainTest.AmpMock.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Star.CrossDomainTest.AmpMock.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Star.CrossDomainTest.AmpMock.dll"]