FROM mcr.microsoft.com/dotnet/sdk:8.0

WORKDIR /app
# copy over the SQL file to the container for automatic seeding of the MySQL DB
COPY . .

RUN dotnet restore
RUN dotnet publish -c Release -o out

WORKDIR /app/out 

CMD ["dotnet", "QuoteGeneratorAPI.dll"]