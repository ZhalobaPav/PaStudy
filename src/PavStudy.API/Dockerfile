FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["PavStudy.API/PavStudy.API.csproj", "PavStudy.API/"]
COPY ["PaStudy.Core/PaStudy.Core.csproj", "PaStudy.Core/"]
COPY ["PaStudy.Infrastructure/PaStudy.Infrastructure.csproj", "PaStudy.Infrastructure/"]
COPY ["PaStudy.Contracts/PaStudy.Contracts.csproj", "PaStudy.Contracts/"]

RUN dotnet restore "PavStudy.API/PavStudy.API.csproj"

COPY . .

WORKDIR "/src/PavStudy.API"
RUN dotnet publish "PavStudy.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENTRYPOINT ["dotnet", "PavStudy.API.dll"]