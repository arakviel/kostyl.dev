FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY Shop.csproj .
RUN dotnet restore
COPY . .
RUN dotnet publish -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
# Застосунок працює від звичайного користувача, тож папку для файлового sink створюємо заздалегідь.
RUN mkdir logs && chown $APP_UID logs
USER $APP_UID
ENTRYPOINT ["dotnet", "Shop.dll"]
