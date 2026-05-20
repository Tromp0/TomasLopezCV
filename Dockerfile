# Stage 1: Build Tailwind CSS
FROM node:20-alpine AS css-builder
WORKDIR /app
COPY package.json ./
RUN npm install
COPY tailwind.config.js ./
COPY wwwroot/css/input.css ./wwwroot/css/
COPY Components/ ./Components/
RUN npm run build:css

# Stage 2: Build .NET app
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /app
COPY *.csproj ./
RUN dotnet restore
COPY . .
COPY --from=css-builder /app/wwwroot/css/app.css ./wwwroot/css/app.css
RUN dotnet publish -c Release -o /publish --no-restore

# Stage 3: Runtime image (smaller, sin SDK)
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /publish .
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
ENTRYPOINT ["dotnet", "Portfolio.dll"]
