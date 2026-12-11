FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY DigitalBank.Api/DigitalBank.Api.csproj DigitalBank.Api/
COPY DigitalBank.Application/DigitalBank.Application.csproj DigitalBank.Application/
COPY DigitalBank.Domain/DigitalBank.Domain.csproj DigitalBank.Domain/
COPY DigitalBank.Infrastructure/DigitalBank.Infrastructure.csproj DigitalBank.Infrastructure/
RUN dotnet restore DigitalBank.Api/DigitalBank.Api.csproj

COPY DigitalBank.Api/ DigitalBank.Api/
COPY DigitalBank.Application/ DigitalBank.Application/
COPY DigitalBank.Domain/ DigitalBank.Domain/
COPY DigitalBank.Infrastructure/ DigitalBank.Infrastructure/
RUN dotnet publish DigitalBank.Api/DigitalBank.Api.csproj --configuration Release --no-restore --output /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_HTTP_PORTS=8080 \
    ASPNETCORE_ENVIRONMENT=Production
EXPOSE 8080
USER app

ENTRYPOINT ["dotnet", "DigitalBank.Api.dll"]
