FROM node:22-alpine AS frontend-build
WORKDIR /web
COPY src/PersonalFinance-Angular/package.json src/PersonalFinance-Angular/package-lock.json ./
RUN npm ci
COPY src/PersonalFinance-Angular/ ./
RUN npm run build -- --configuration production

FROM mcr.microsoft.com/dotnet/sdk:10.0-alpine AS backend-build
WORKDIR /src

COPY src/PersonalFinance-API/Dominio/Dominio.csproj src/PersonalFinance-API/Dominio/
COPY src/PersonalFinance-API/Infra/Infra.csproj src/PersonalFinance-API/Infra/
COPY src/PersonalFinance-API/Aplicacao/Aplicacao.csproj src/PersonalFinance-API/Aplicacao/
COPY src/PersonalFinance-API/PersonalFinance-API/PersonalFinance-API.csproj src/PersonalFinance-API/PersonalFinance-API/
RUN dotnet restore src/PersonalFinance-API/PersonalFinance-API/PersonalFinance-API.csproj

COPY src/PersonalFinance-API/ src/PersonalFinance-API/
COPY --from=frontend-build /web/dist/PersonalFinance-Angular/browser/ src/PersonalFinance-API/PersonalFinance-API/wwwroot/
RUN dotnet publish src/PersonalFinance-API/PersonalFinance-API/PersonalFinance-API.csproj \
    --configuration Release \
    --no-restore \
    --output /app/publish \
    -p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0-alpine AS final
RUN apk add --no-cache icu-libs
WORKDIR /app
COPY --from=backend-build /app/publish/ ./

ENV DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=false \
    DOTNET_gcServer=0 \
    ASPNETCORE_URLS=http://+:10000

USER $APP_UID
EXPOSE 10000
ENTRYPOINT ["sh", "-c", "export ASPNETCORE_URLS=http://+:${PORT:-10000}; exec dotnet PersonalFinance-API.dll"]
