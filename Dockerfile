FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

COPY src/OnlinePetAdoption.Web/OnlinePetAdoption.Web.csproj src/OnlinePetAdoption.Web/
RUN dotnet restore src/OnlinePetAdoption.Web/OnlinePetAdoption.Web.csproj

COPY src/OnlinePetAdoption.Web/ src/OnlinePetAdoption.Web/

RUN dotnet publish src/OnlinePetAdoption.Web/OnlinePetAdoption.Web.csproj \
    --configuration Release \
    --no-restore \
    --output /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime

WORKDIR /app

COPY --from=build /app/publish .

RUN mkdir -p /app/App_Data && chown -R app:app /app/App_Data

ENV ASPNETCORE_URLS=http://+:8080
ENV Adoptions__StoragePath=/app/App_Data/applications.json

EXPOSE 8080

USER app

ENTRYPOINT ["dotnet", "OnlinePetAdoption.Web.dll"]