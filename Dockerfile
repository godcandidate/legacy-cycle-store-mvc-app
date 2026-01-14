FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["AdventureWorksMVC/AdventureWorksMVC_2013.csproj", "AdventureWorksMVC/"]
RUN dotnet restore "AdventureWorksMVC/AdventureWorksMVC_2013.csproj"
COPY . .
WORKDIR "/src/AdventureWorksMVC"
RUN dotnet build "AdventureWorksMVC_2013.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "AdventureWorksMVC_2013.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "AdventureWorks.dll"]
