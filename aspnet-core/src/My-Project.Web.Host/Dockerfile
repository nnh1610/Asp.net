FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

WORKDIR /src
COPY ["src/My-Project.Web.Host/My-Project.Web.Host.csproj", "src/My-Project.Web.Host/"]
COPY ["src/My-Project.Web.Core/My-Project.Web.Core.csproj", "src/My-Project.Web.Core/"]
COPY ["src/My-Project.Application/My-Project.Application.csproj", "src/My-Project.Application/"]
COPY ["src/My-Project.Core/My-Project.Core.csproj", "src/My-Project.Core/"]
COPY ["src/My-Project.EntityFrameworkCore/My-Project.EntityFrameworkCore.csproj", "src/My-Project.EntityFrameworkCore/"]
WORKDIR "/src/src/My-Project.Web.Host"
RUN dotnet restore 

WORKDIR /src
COPY ["src/My-Project.Web.Host", "src/My-Project.Web.Host"]
COPY ["src/My-Project.Web.Core", "src/My-Project.Web.Core"]
COPY ["src/My-Project.Application", "src/My-Project.Application"]
COPY ["src/My-Project.Core", "src/My-Project.Core"]
COPY ["src/My-Project.EntityFrameworkCore", "src/My-Project.EntityFrameworkCore"]
WORKDIR "/src/src/My-Project.Web.Host"
RUN dotnet publish -c Release -o /publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0
EXPOSE 80
WORKDIR /app
COPY --from=build /publish .
ENTRYPOINT ["dotnet", "My-Project.Web.Host.dll"]
