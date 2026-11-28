FROM mcr.microsoft.com/dotnet/sdk:8.0

WORKDIR /app
# copy over the SQL file to the container for automatic seeding of the MySQL DB
COPY . .

RUN ls -la


RUN dotnet restore *.csproj
RUN dotnet publish *.csproj -c Release -o out

WORKDIR /app/out 

CMD ["dotnet", "QuoteGeneratorAPI.dll"]