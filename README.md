# Tre i rad (Tic-Tac-Toe)

![CI](https://github.com/robert-sw/games-tictactoe/actions/workflows/ci.yml/badge.svg)

Konsolspel i C# / .NET 10, byggt spec-först med BDD (Reqnroll + Gherkin på svenska)
och Clean Architecture.

## Köra spelet

```bash
dotnet run --project TicTacToe.Console
```

Eller i Docker (interaktiv terminal krävs för att mata in drag):

```bash
docker build -t games-tictactoe .
docker run -it --rm games-tictactoe
```

Välj läge i menyn: 1 = människa mot människa, 2 = människa mot bot, 3 = bot mot bot.
Ange drag med en siffra 1-9 (rutorna numreras radvis uppifrån).

## Köra testerna

```bash
dotnet test        # från repo-roten
```

57 testfall: Reqnroll-scenarier för spelreglerna (start, turordning, ogiltiga drag,
vinst, 3-dragsregeln, oavgjort, avslutat parti, sessionsflöde) + xUnit för bot,
rendering, inmatning, post-game-parsning, EOF-hantering, brädets indexvakt och
3-dragsregelns per-spelare-räkning.

## Kodstil

```bash
mise run format    # formaterar enligt .editorconfig
mise run lint      # verifierar formatering utan att ändra (samma som CI)
```

Stilen är kodifierad i `.editorconfig` och upprätthålls av `dotnet format`. CI kör
`dotnet format --verify-no-changes` på varje pull request, så formatavvikelser stoppar bygget.

## Projektstruktur (Clean Architecture)

| Projekt | Ansvar |
|---------|--------|
| `TicTacToe.Domain` | Spelregler och tillstånd, noll utgående beroenden |
| `TicTacToe.Console` | Konsol-UI (rendering, inmatning), tunn adapter ovanpå Domain |
| `TicTacToe.Specs` | Reqnroll-scenarier + xUnit-tester |

Domain känner inte till Console. En framtida webbfrontend kan läggas till som ett
syskonprojekt till Console utan att röra en rad i spelreglerna.

## Regeltolkning (3-dragsregeln)

Enligt förtydligande av uppgiften (variant 1): när båda spelare satt sina tre markeringar är
partiet slut. Har ingen tre i rad då blir det **oavgjort**. Normal vinstkoll gäller varje
drag, en vinst räknas direkt när den uppstår, draggränsen avgör bara utfallet när ingen
vunnit. Regeln är inkapslad bakom `IDrawRule` så den kan bytas utan att röra övrig kod.

## Designval

- **Spec-först (BDD):** spelreglerna skrevs som röd Gherkin innan implementationen, synligt i git-historiken.
- **Result-objekt** (`MoveResult`, `GameResult`) med privat konstruktor + namngivna factories gör ogiltiga tillstånd omöjliga att konstruera; `Game` vaktar dessutom partiets slut - drag efter vinst eller oavgjort avvisas i domänen, inte av UI-loopen.
- **Utbytbara policies bakom interface** (`IStartingPlayerSelector`, `IDrawRule`, `IPlayer`) håller domänen okunnig om detaljer den inte behöver.
- **Sessionsflödet i domänen:** `GameSession` äger nytt parti/avsluta, så även flödet är spec-testbart - konsolloopen är ren IO.
- **Validering vid gränsen:** `MoveParser` släpper bara igenom 1-9, så domänen aldrig ser en ruta utanför brädet via inmatningen.
- **Kontrollerad avslutning vid EOF:** stängd stdin (Ctrl-D, slut på pipe:ad input, `docker run` utan `-it`) avslutar spelet snyggt via `ConsoleInput.ReadLine` + `InputClosedException` i stället för att loopa på ogiltigt-inmatning.
- **Bot** = enkel heuristik (vinn → blockera → center/hörn), inte minimax, tillräckligt för spelet och lätt att förklara.
- **CI:** GitHub Actions formatkontrollerar, bygger och kör hela testsviten i Release på varje pull request mot `main`, med beroendegrafen fryst via `packages.lock.json` och `dotnet restore --locked-mode`.

## Tidslogg

| Datum      | Pass | Tid                     | Vad |
|------------|------|-------------------------|-----|
| 2026-07-17 | Domän + bot | ca 1h40 (20:33-22:13)   | Setup, röda specs, hela regelverket, vinstdetektion, 3-dragsregel, oavgjort, botheuristik |
| 2026-07-17 | Konsol + leverans | ca 50 min (23:51-00:50) | Rendering, inmatning, spelloop, lägesval, sessionsflöde, rita-om-på-plats, CI, Docker |
| 2026-07-18 | Granskning + härdning | ca 1h (20:30-21:30) | Kodgranskning med fixar: EOF-hantering, spelet-är-slut-vakt, spec-luckor, UTF-8, indexvakt, 3-dragsregeln per spelare, låst beroendegraf, Docker icke-root, CI-härdning |

Totalt ca 4 timmar aktiv tid.

## AI-användning

Jag använde AI som bollplank för designdiskussion och avvägningar (arkitektur, testupplägg,
kantfall) samt för autocomplete av tester och boilerplate.
