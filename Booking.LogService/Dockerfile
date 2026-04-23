FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["Booking.LogService/Booking.LogService.csproj", "Booking.LogService/"]
RUN dotnet restore "Booking.LogService/Booking.LogService.csproj"

COPY . .
WORKDIR "/src/Booking.LogService"
RUN dotnet publish "Booking.LogService.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "Booking.LogService.dll"]
