FROM mcr.microsoft.com/dotnet/nightly/sdk:10.0 AS build


WORKDIR /src

# copy backend بالكامل
COPY . /src

# restore باستخدام المسار الصحيح
RUN dotnet restore /src/MonitoringSystem.WebAPI/MonitoringSystem.WebAPI.csproj

# run unit tests
RUN dotnet test /src/MonitoringSystem.Tests/MonitoringSystem.Tests.csproj -c Release --logger "console;verbosity=detailed"


# publish
RUN dotnet publish /src/MonitoringSystem.WebAPI/MonitoringSystem.WebAPI.csproj -c Release -o /app/publish

# runtime image
FROM mcr.microsoft.com/dotnet/aspnet:8.0

WORKDIR /app

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "MonitoringSystem.WebAPI.dll"]
