FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy only the .csproj files first so the restore layer stays cached until the packages change
COPY ChangeOil.Common.Services/ChangeOil.Common.Services.csproj ChangeOil.Common.Services/
COPY ChangeOil.Model/ChangeOil.Model.csproj ChangeOil.Model/
COPY ChangeOil.Services/ChangeOil.Services.csproj ChangeOil.Services/
COPY ChangeOil.WebAPI/ChangeOil.WebAPI.csproj ChangeOil.WebAPI/
RUN dotnet restore ChangeOil.WebAPI/ChangeOil.WebAPI.csproj

COPY ChangeOil.Common.Services/ ChangeOil.Common.Services/
COPY ChangeOil.Model/ ChangeOil.Model/
COPY ChangeOil.Services/ ChangeOil.Services/
COPY ChangeOil.WebAPI/ ChangeOil.WebAPI/
RUN dotnet publish ChangeOil.WebAPI/ChangeOil.WebAPI.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app .
ENTRYPOINT ["dotnet", "ChangeOil.WebAPI.dll"]
