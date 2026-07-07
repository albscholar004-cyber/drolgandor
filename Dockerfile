# --- Build stage ---
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY src/DrolGandor.Domain/DrolGandor.Domain.csproj src/DrolGandor.Domain/
COPY src/DrolGandor.Application/DrolGandor.Application.csproj src/DrolGandor.Application/
COPY src/DrolGandor.Infrastructure/DrolGandor.Infrastructure.csproj src/DrolGandor.Infrastructure/
COPY src/DrolGandor.Api/DrolGandor.Api.csproj src/DrolGandor.Api/
RUN dotnet restore src/DrolGandor.Api/DrolGandor.Api.csproj

COPY src/ src/
RUN dotnet publish src/DrolGandor.Api/DrolGandor.Api.csproj -c Release -o /app --no-restore

# --- Runtime stage ---
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

RUN adduser --disabled-password --gecos "" appuser && chown -R appuser /app
USER appuser

COPY --from=build /app .

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "DrolGandor.Api.dll"]
