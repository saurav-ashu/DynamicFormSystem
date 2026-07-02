# syntax=docker/dockerfile:1

# ---------- Build stage ----------
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy only the csproj first so Docker can cache the restore layer
# (this file only changes when you add/remove NuGet packages)
COPY DynamicFormSystem.Api/DynamicFormSystem.Api.csproj DynamicFormSystem.Api/
RUN dotnet restore DynamicFormSystem.Api/DynamicFormSystem.Api.csproj

# Now copy the rest of the source and publish
COPY DynamicFormSystem.Api/ DynamicFormSystem.Api/
WORKDIR /src/DynamicFormSystem.Api
RUN dotnet publish -c Release -o /app/publish --no-restore

# ---------- Runtime stage ----------
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

# ASP.NET Core images listen on 8080 by default since .NET 8+
EXPOSE 8080

ENTRYPOINT ["dotnet", "DynamicFormSystem.Api.dll"]
