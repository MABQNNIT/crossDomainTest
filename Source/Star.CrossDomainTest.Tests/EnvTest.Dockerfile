#docker build --build-arg HEADED=0 -t playwright-tests .
#docker run --rm -e CERTPASSWORD="xxx" playwright-tests

FROM mcr.microsoft.com/playwright/dotnet:v1.52.0-jammy

WORKDIR /app

COPY ["*.pfx", "/app/certificates/"]
COPY . ./

ARG HEADED=0
ENV HEADED=$HEADED

RUN dotnet build
CMD ["dotnet", "test", "--no-build"]