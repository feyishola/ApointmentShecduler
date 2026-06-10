# src/AppointmentScheduler.WebAPI/Dockerfile
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy solution and project files
COPY AppointmentScheduler.sln ./
COPY src/AppointmentScheduler.Domain/*.csproj src/AppointmentScheduler.Domain/
COPY src/AppointmentScheduler.Application/*.csproj src/AppointmentScheduler.Application/
COPY src/AppointmentScheduler.Infrastructure/*.csproj src/AppointmentScheduler.Infrastructure/
COPY src/AppointmentScheduler.WebAPI/*.csproj src/AppointmentScheduler.WebAPI/

# Restore packages
RUN dotnet restore

# Copy source code
COPY . .

# Build and publish
WORKDIR /src/src/AppointmentScheduler.WebAPI
RUN dotnet publish -c Release -o /app/publish

# Runtime image
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
EXPOSE 80
EXPOSE 443

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "AppointmentScheduler.WebAPI.dll"]