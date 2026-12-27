FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src
COPY demo-gh300.csproj ./
RUN dotnet restore
COPY . ./
RUN dotnet publish demo-gh300.csproj --no-restore --configuration Release --output /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS runtime
WORKDIR /app
ENV ASPNETCORE_HTTP_PORTS=8080 \
    ConnectionStrings__Employees="Data Source=/data/employees.db;Cache=Shared;Default Timeout=10"
EXPOSE 8080
RUN mkdir -p /data && chown 10001:10001 /data
VOLUME ["/data"]
COPY --from=build --chown=10001:10001 /app/publish ./
USER 10001
ENTRYPOINT ["dotnet", "demo-gh300.dll"]
