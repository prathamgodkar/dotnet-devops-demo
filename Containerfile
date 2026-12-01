FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src
COPY ["DevOpsDemo.Api/DevOpsDemo.Api.csproj", "DevOpsDemo.Api/"]
RUN dotnet restore "DevOpsDemo.Api/DevOpsDemo.Api.csproj"
COPY . .
WORKDIR "/src/DevOpsDemo.Api"
RUN dotnet publish "DevOpsDemo.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
USER 1001
ENTRYPOINT ["dotnet", "DevOpsDemo.Api.dll"]
