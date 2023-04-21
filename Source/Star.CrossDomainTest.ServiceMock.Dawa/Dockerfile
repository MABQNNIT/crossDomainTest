#See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/runtime:7.0 AS base
WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:7.0 AS build
WORKDIR /src
COPY ["NuGet.Config", "."]
COPY ["Star.CrossDomainTest.ServiceMock.Dawa/Star.CrossDomainTest.ServiceMock.Dawa.csproj", "Star.CrossDomainTest.ServiceMock.Dawa/"]
RUN dotnet restore "Star.CrossDomainTest.ServiceMock.Dawa/Star.CrossDomainTest.ServiceMock.Dawa.csproj"
COPY . .
WORKDIR "/src/Star.CrossDomainTest.ServiceMock.Dawa"
RUN dotnet build "Star.CrossDomainTest.ServiceMock.Dawa.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Star.CrossDomainTest.ServiceMock.Dawa.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Star.CrossDomainTest.ServiceMock.Dawa.dll"]