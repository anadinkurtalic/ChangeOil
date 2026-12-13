FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ChangeOil.Common.Services/ChangeOil.Common.Services.csproj ChangeOil.Common.Services/
COPY ChangeOil.Model/ChangeOil.Model.csproj ChangeOil.Model/
COPY ChangeOil.Worker/ChangeOil.Worker.csproj ChangeOil.Worker/
RUN dotnet restore ChangeOil.Worker/ChangeOil.Worker.csproj

COPY ChangeOil.Common.Services/ ChangeOil.Common.Services/
COPY ChangeOil.Model/ ChangeOil.Model/
COPY ChangeOil.Worker/ ChangeOil.Worker/
RUN dotnet publish ChangeOil.Worker/ChangeOil.Worker.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/runtime:10.0 AS runtime
WORKDIR /app
COPY --from=build /app .
ENTRYPOINT ["dotnet", "ChangeOil.Worker.dll"]
