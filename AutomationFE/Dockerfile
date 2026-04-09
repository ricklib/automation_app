# Build on native platform, target ARM64
FROM --platform=$BUILDPLATFORM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG TARGETARCH
WORKDIR /src

# Copy csproj files and restore for target architecture
COPY ["AutomationFE.csproj", "./"]
RUN dotnet restore "AutomationFE.csproj" -a $TARGETARCH

# Copy everything and build for target architecture
COPY . .
RUN dotnet publish -c Release -o /app/publish -a $TARGETARCH --no-restore

# Runtime runs on target platform (ARM64)
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

# Listen on port 80 for http
ENV ASPNETCORE_URLS=http://+:80

# API base address
ENV ApiBaseUrl=http://api:5000/

ENTRYPOINT ["dotnet", "AutomationFE.dll"]
