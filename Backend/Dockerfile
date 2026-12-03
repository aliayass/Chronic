FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["src/Presentation/WebAPI/Chronic.WebAPI.csproj", "Presentation/WebAPI/"]
COPY ["src/Core/Application/Chronic.Application.csproj", "Core/Application/"]
COPY ["src/Core/Domain/Chronic.Domain.csproj", "Core/Domain/"]
COPY ["src/Infrastructure/Infrastructure/Chronic.Infrastructure.csproj", "Infrastructure/Infrastructure/"]
COPY ["src/Infrastructure/Persistence/Chronic.Persistence.csproj", "Infrastructure/Persistence/"]

RUN dotnet restore "Presentation/WebAPI/Chronic.WebAPI.csproj"

COPY src/ .

RUN dotnet publish "Presentation/WebAPI/Chronic.WebAPI.csproj" \
    -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
# Root olmayan kullanıcıyla çalış (aspnet imajındaki hazır "app" kullanıcısı)
USER $APP_UID
ENTRYPOINT ["dotnet", "Chronic.WebAPI.dll"]
