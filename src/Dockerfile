FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY TodoApi.WebApi/TodoApi.WebApi.csproj TodoApi.WebApi/
COPY TodoApi.Auth/TodoApi.Auth.csproj TodoApi.Auth/
COPY TodoApi.BusinessLogic/TodoApi.BusinessLogic.csproj TodoApi.BusinessLogic/
COPY TodoApi.DataAccess/TodoApi.DataAccess.csproj TodoApi.DataAccess/
COPY TodoApi.Shared/TodoApi.Shared.csproj TodoApi.Shared/
RUN dotnet restore TodoApi.WebApi/TodoApi.WebApi.csproj

COPY . .
RUN dotnet publish TodoApi.WebApi/TodoApi.WebApi.csproj -c Release -o /app/publish --no-restore -p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
USER app
EXPOSE 8080
ENTRYPOINT ["dotnet", "TodoApi.WebApi.dll"]
