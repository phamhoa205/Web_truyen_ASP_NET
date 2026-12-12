# Giai đoạn 1: Build ứng dụng
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["web_quan_ly_ban_sach_truyen.csproj", "./"]
RUN dotnet restore "web_quan_ly_ban_sach_truyen.csproj"

COPY . .
RUN dotnet publish "web_quan_ly_ban_sach_truyen.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Giai đoạn 2: Chạy ứng dụng
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "web_quan_ly_ban_sach_truyen.dll"]