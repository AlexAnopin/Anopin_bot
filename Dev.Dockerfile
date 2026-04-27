FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER $APP_UID
WORKDIR /home/app
EXPOSE 5000

ENV ASPNETCORE_ENVIRONMENT=Development

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Anopin.TelegramBot.Web/Anopin.TelegramBot.Web.csproj", "Anopin.TelegramBot.Web/"]
COPY ["Anopin.TelegramBot.Database/Anopin.TelegramBot.Database.csproj", "Anopin.TelegramBot.Database/"]
COPY ["Anopin.TelegramBot.Bot/Anopin.TelegramBot.Bot.csproj", "Anopin.TelegramBot.Bot/"]
COPY ["Anopin.TelegramBot.Matrix/Anopin.TelegramBot.Matrix.csproj", "Anopin.TelegramBot.Matrix/"]
COPY ["Anopin.TelegramBot.UseCases/Anopin.TelegramBot.UseCases.csproj", "Anopin.TelegramBot.UseCases/"]
RUN dotnet restore "Anopin.TelegramBot.Web/Anopin.TelegramBot.Web.csproj"
COPY . .
WORKDIR "/src/Anopin.TelegramBot.Web"
RUN dotnet build "Anopin.TelegramBot.Web.csproj" -c $BUILD_CONFIGURATION -o /home/app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "Anopin.TelegramBot.Web.csproj" -c $BUILD_CONFIGURATION -o /home/app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /home/app
COPY --from=publish /home/app/publish .
ENTRYPOINT ["dotnet", "Anopin.TelegramBot.Web.dll", "--urls http://0.0.0.0:5000"]
