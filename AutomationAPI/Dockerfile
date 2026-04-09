# Build on native platform, target ARM64
FROM --platform=$BUILDPLATFORM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG TARGETARCH
WORKDIR /src

# Copy csproj files and restore for target architecture
COPY ["AutomationAPI/AutomationAPI.csproj", "AutomationAPI/"]
COPY ["AutomationBE/AutomationBE.csproj", "AutomationBE/"]
RUN dotnet restore "AutomationAPI/AutomationAPI.csproj" -a $TARGETARCH

# Copy everything and publish for target architecture
COPY . .
WORKDIR /src/AutomationAPI
RUN dotnet publish -c Release -o /app/publish -a $TARGETARCH --no-restore

# Runtime runs on target platform (ARM64)
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:5000

ENTRYPOINT ["dotnet", "AutomationAPI.dll"]
