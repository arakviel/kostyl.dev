FROM mcr.microsoft.com/dotnet/sdk:latest
WORKDIR /app
COPY . .
RUN apt-get update
RUN apt-get install curl
RUN cd src/TaskManager.Api && dotnet publish -o /app/out
ENV ConnectionStrings__Default="Host=db;Database=taskmanager;Username=taskmanager;Password=taskmanager"
EXPOSE 8080
ENTRYPOINT dotnet out/TaskManager.Api.dll
