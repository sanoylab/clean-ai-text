FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY ["clean-ai-content.csproj", "./"]
RUN dotnet restore "clean-ai-content.csproj"
COPY . .
WORKDIR "/src"
RUN dotnet build "clean-ai-content.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "clean-ai-content.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
EXPOSE 8080
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "clean-ai-content.dll"]

