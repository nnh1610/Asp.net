FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

RUN dotnet tool install -g Microsoft.Web.LibraryManager.Cli
RUN ln -s ~/.dotnet/tools/libman /usr/local/bin/libman

WORKDIR /src
COPY ["src/My-Project.Web.Mvc/My-Project.Web.Mvc.csproj", "src/My-Project.Web.Mvc/"]
COPY ["src/My-Project.Web.Core/My-Project.Web.Core.csproj", "src/My-Project.Web.Core/"]
COPY ["src/My-Project.Application/My-Project.Application.csproj", "src/My-Project.Application/"]
COPY ["src/My-Project.Core/My-Project.Core.csproj", "src/My-Project.Core/"]
COPY ["src/My-Project.EntityFrameworkCore/My-Project.EntityFrameworkCore.csproj", "src/My-Project.EntityFrameworkCore/"]
WORKDIR "/src/src/My-Project.Web.Mvc"
RUN dotnet restore 

WORKDIR /src
COPY ["src/My-Project.Web.Mvc", "src/My-Project.Web.Mvc"]
COPY ["src/My-Project.Web.Core", "src/My-Project.Web.Core"]
COPY ["src/My-Project.Application", "src/My-Project.Application"]
COPY ["src/My-Project.Core", "src/My-Project.Core"]
COPY ["src/My-Project.EntityFrameworkCore", "src/My-Project.EntityFrameworkCore"]
WORKDIR "/src/src/My-Project.Web.Mvc"
RUN libman restore
RUN dotnet publish -c Release -o /publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0
EXPOSE 80
WORKDIR /app
COPY --from=build /publish .
ENTRYPOINT ["dotnet", "My-Project.Web.Mvc.dll"]
