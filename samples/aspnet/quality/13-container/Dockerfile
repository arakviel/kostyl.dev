# фронтенд збирається окремо: у фінальному образі Node.js не потрібен
FROM node:26.15.1-alpine AS web
WORKDIR /src/web
COPY web/package.json web/package-lock.json ./
RUN npm ci
COPY web/ ./
RUN npm run build

FROM mcr.microsoft.com/dotnet/sdk:10.0.404 AS build
WORKDIR /src
COPY . .
RUN dotnet publish src/TaskManager.Api --configuration Release --output /out

# chiseled: лише середовище виконання, без shell і пакетного менеджера
FROM mcr.microsoft.com/dotnet/aspnet:10.0.16-noble-chiseled AS final
WORKDIR /app
COPY --from=build /out ./
COPY --from=web /src/web/dist ./wwwroot/
# APP_UID — числовий ідентифікатор із базового образу, Hadolint його не бачить
# hadolint ignore=DL3066
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "TaskManager.Api.dll"]
