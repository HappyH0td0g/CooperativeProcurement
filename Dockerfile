FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["CoopertaiveProcurement.WebAPI/CoopertaiveProcurement.WebAPI.csproj", "CoopertaiveProcurement.WebAPI/"]
COPY ["CoopertaiveProcurement.Core/CoopertaiveProcurement.Core.csproj", "CoopertaiveProcurement.Core/"]

COPY . .
RUN dotnet restore "CoopertaiveProcurement.WebAPI/CoopertaiveProcurement.WebAPI.csproj"

COPY . .

WORKDIR "/src/CoopertaiveProcurement.WebAPI"
RUN dotnet build "CoopertaiveProcurement.WebAPI.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "CoopertaiveProcurement.WebAPI.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
EXPOSE 8080

COPY --from=publish /app/publish .

ENTRYPOINT ["dotnet", "CoopertaiveProcurement.WebAPI.dll"]
