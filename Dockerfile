#############################
#  Base (runtime)
#############################
FROM mcr.microsoft.com/dotnet/aspnet:8.0-alpine AS base
WORKDIR /app

ENV ASPNETCORE_URLS=http://0.0.0.0:8080
EXPOSE 8080

# Globalization for pt-BR
ENV DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=false
RUN apk add --no-cache icu-libs

#############################
#  Build
#############################
FROM mcr.microsoft.com/dotnet/sdk:8.0-alpine AS build
WORKDIR /src

# Copia solution
COPY FCGNotificationApi.sln ./

# Copia os csproj
COPY Presentation/Api/*.csproj Presentation/Api/
COPY Domain/*.csproj Domain/
COPY Infrastructure/*.csproj Infrastructure/
COPY CrossCutting/*.csproj CrossCutting/

# Restore
RUN dotnet restore Presentation/Api/Api.csproj

# Copia tudo
COPY . .

# Publish
RUN dotnet publish Presentation/Api/Api.csproj -c Release -o /app/publish

# Runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0-alpine
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "Api.dll"]
