# 后端 Docker 部署文件
ARG DOTNET_REGISTRY=mcr.microsoft.com

FROM ${DOTNET_REGISTRY}/dotnet/sdk:10.0 AS build
WORKDIR /src

# 先复制项目文件与包配置，利用缓存恢复依赖
COPY NuGet.Config Directory.Build.props Directory.Packages.props ./
COPY food.Api/food.Api.csproj food.Api/
COPY food.Application/food.Application.csproj food.Application/
COPY food.Domain/food.Domain.csproj food.Domain/
COPY food.Infrastructure/food.Infrastructure.csproj food.Infrastructure/
RUN dotnet restore food.Api/food.Api.csproj

COPY . .
RUN dotnet publish food.Api/food.Api.csproj -c Release -o /app/publish --no-restore /p:UseAppHost=false

FROM ${DOTNET_REGISTRY}/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

COPY --from=build /app/publish ./

ENV ASPNETCORE_URLS=http://+:8080 \
    ASPNETCORE_ENVIRONMENT=Production

EXPOSE 8080
USER $APP_UID

ENTRYPOINT ["dotnet", "food.Api.dll"]
