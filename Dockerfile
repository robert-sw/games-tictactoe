# Bygg-steg: SDK-avbilden restore:ar och publicerar konsolappen.
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Kopiera bara projektfilerna först - restore-lagret cachas så länge de är oförändrade.
COPY TicTacToe.Domain/TicTacToe.Domain.csproj TicTacToe.Domain/
COPY TicTacToe.Console/TicTacToe.Console.csproj TicTacToe.Console/
RUN dotnet restore TicTacToe.Console/TicTacToe.Console.csproj

# Kopiera resten av källan och publicera i Release.
COPY TicTacToe.Domain/ TicTacToe.Domain/
COPY TicTacToe.Console/ TicTacToe.Console/
RUN dotnet publish TicTacToe.Console/TicTacToe.Console.csproj -c Release -o /app --no-restore

# Körsteg: den smalare runtime-avbilden kör bara den publicerade appen.
FROM mcr.microsoft.com/dotnet/runtime:10.0 AS runtime
WORKDIR /app
COPY --from=build /app .
ENTRYPOINT ["dotnet", "TicTacToe.Console.dll"]
