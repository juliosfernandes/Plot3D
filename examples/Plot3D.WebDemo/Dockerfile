# Plot3D web demo. Build from the repository root:
#   docker build -f examples/Plot3D.WebDemo/Dockerfile -t plot3d-web .
#   docker run -p 8080:8080 plot3d-web        ->  http://localhost:8080
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY src/ src/
COPY examples/ examples/
RUN dotnet publish examples/Plot3D.WebDemo/Plot3D.WebDemo.csproj -c Release -o /app

FROM mcr.microsoft.com/dotnet/aspnet:8.0
# SkiaSharp needs fontconfig to find fonts; Liberation Sans has the metrics the layout uses (Arial-compatible)
RUN apt-get update && apt-get install -y --no-install-recommends libfontconfig1 fonts-liberation \
    && rm -rf /var/lib/apt/lists/*
WORKDIR /app
COPY --from=build /app .
ENV PORT=8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "Plot3D.WebDemo.dll"]
