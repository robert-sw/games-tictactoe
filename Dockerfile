# Bygg-steg: SDK-avbilden restore:ar och publicerar konsolappen.
FROM mcr.microsoft.com/dotnet/sdk:10.0@sha256:ed034a8bf0b24ded0cbbac07e17825d8e9ebfe21e308191d0f7421eaf5ad4664 AS build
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
FROM mcr.microsoft.com/dotnet/runtime:10.0@sha256:ed5d539b27842d656a06a5984dbcb5114d3e885fbada612a49a5a7c3c3a44e1c AS runtime
WORKDIR /app
COPY --from=build /app .

USER app
ENTRYPOINT ["dotnet", "TicTacToe.Console.dll"]
