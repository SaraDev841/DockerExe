FROM mcr.microsoft.com/dotnet/sdk:7.0 AS build
WORKDIR /src
COPY ["FinalProject.csproj", "./"]
RUN dotnet restore "FinalProject.csproj"
COPY . .
RUN dotnet build "FinalProject.csproj" -c Release -o /app/build
RUN dotnet publish "FinalProject.csproj" -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:7.0
WORKDIR /app
EXPOSE 7128
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=https://+:7128
ENV ASPNETCORE_HTTPS_PORT=7128
ENV ASPNETCORE_Kestrel__Certificates__Default__Password=YourCertPassword123!
ENV ASPNETCORE_Kestrel__Certificates__Default__Path=/https/aspnetapp.pfx

ENTRYPOINT ["dotnet", "FinalProject.dll"]