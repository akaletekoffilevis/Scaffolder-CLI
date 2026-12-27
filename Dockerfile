FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY Scaffolder/Scaffolder.csproj Scaffolder/
RUN dotnet restore Scaffolder/Scaffolder.csproj
COPY Scaffolder/ Scaffolder/
RUN dotnet publish Scaffolder/Scaffolder.csproj -c Release -r linux-x64 --self-contained -o /app/publish

FROM mcr.microsoft.com/dotnet/runtime:10.0
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["./scaffold"]