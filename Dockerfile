# Stage 1: Build - Sử dụng SDK image để xây dựng ứng dụng
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["ShopVegetable.csproj", "."]
RUN dotnet restore "ShopVegetable.csproj"
COPY . .
WORKDIR "/src"
RUN dotnet build "ShopVegetable.csproj" -c Release -o /app/build

# Stage 2: Publish - Xuất bản ứng dụng
FROM build AS publish
RUN dotnet publish "ShopVegetable.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Stage 3: Final - Tạo image cuối cùng bằng runtime image
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "ShopVegetable.dll"]