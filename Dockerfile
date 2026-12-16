FROM https://microsoft.com AS build
WORKDIR /src
COPY ["MoonlitChapter.csproj", "./"]
RUN dotnet restore "MoonlitChapter.csproj"
COPY . .
RUN dotnet publish "MoonlitChapter.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM https://microsoft.com AS final
WORKDIR /app
EXPOSE 8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "MoonlitChapter.dll"]
