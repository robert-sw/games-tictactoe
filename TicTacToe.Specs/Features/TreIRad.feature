# language: sv
Egenskap: Tre i rad
Som spelare vill jag att spelet följer reglerna korrekt,
så att partiet blir rättvist och förutsägbart.

# --- Vem börjar ---

Scenario: Startspelaren väljs av en seedad slumpkälla
    Givet en slumpkälla seedad med värdet 1
    När ett parti startar
    Så är startspelaren X

Scenario: En annan seed ger den andra spelaren
    Givet en slumpkälla seedad med värdet 2
    När ett parti startar
    Så är startspelaren O

# --- Draglägga och turordning ---

Scenario: Turordning
    Givet ett tomt bräde
    När X lägger på ruta 5
    Så är det O:s tur att lägga nästa drag

Scenario: En spelare får inte lägga två drag i följd
    Givet ett tomt bräde
    När X lägger på ruta 5
    Och X lägger på ruta 1
    Så avvisas draget med orsaken "Inte din tur"

Scenario: Ogiltigt drag på upptagen ruta
    Givet ett bräde där ruta 5 är upptagen av X
    När O försöker lägga på ruta 5
    Så avvisas draget med orsaken "Rutan är upptagen"

Scenario: Ogiltigt drag utanför brädet
    Givet ett tomt bräde
    När X försöker lägga på ruta 10
    Så avvisas draget med orsaken "Rutan är utanför brädet"

# --- Vinst ---

Scenariomall: Vinst med tre i rad
    Givet ett bräde där X har markeringar på rutorna <ruta1>, <ruta2> och <ruta3>
    Så har X vunnit

Exempel:
    | ruta1 | ruta2 | ruta3 |
    |     1 |     2 |     3 |
    |     4 |     5 |     6 |
    |     7 |     8 |     9 |
    |     1 |     4 |     7 |
    |     2 |     5 |     8 |
    |     3 |     6 |     9 |
    |     1 |     5 |     9 |
    |     3 |     5 |     7 |

Scenario: O vinner med tre i rad
    Givet ett bräde där O har markeringar på rutorna 1, 2 och 3
    Så har O vunnit

Scenario: Vinst på partiets sjätte och sista drag räknas som vinst, inte oavgjort
    Givet ett tomt bräde
    När X lägger på ruta 4
    Och O lägger på ruta 1
    Och X lägger på ruta 5
    Och O lägger på ruta 2
    Och X lägger på ruta 7
    Och O lägger på ruta 3
    Så har O vunnit
    Och är partiet inte oavgjort

# --- Oavgjort ---

Scenario: 3-dragsregeln
    Givet ett bräde där X och O tillsammans gjort sex drag utan att någon har tre i rad
    Så är partiet oavgjort
    Och resultatet är skilt från en vinst

Scenario: Ett genomspelat parti utan tre i rad blir oavgjort
    Givet ett tomt bräde
    När X lägger på ruta 1
    Och O lägger på ruta 2
    Och X lägger på ruta 3
    Och O lägger på ruta 4
    Och X lägger på ruta 5
    Och O lägger på ruta 6
    Så är partiet oavgjort

# --- Avslutat parti ---

Scenario: Inga drag accepteras efter en vinst
    Givet att ett parti precis är slut
    När O lägger på ruta 9
    Så avvisas draget med orsaken "Partiet är redan avslutat"

Scenario: Inga drag accepteras efter ett oavgjort parti
    Givet ett tomt bräde
    När X lägger på ruta 1
    Och O lägger på ruta 2
    Och X lägger på ruta 3
    Och O lägger på ruta 4
    Och X lägger på ruta 5
    Och O lägger på ruta 6
    Och X lägger på ruta 7
    Så avvisas draget med orsaken "Partiet är redan avslutat"

# --- Sessionsflöde ---

Scenario: Nytt spel
    Givet att ett parti precis är slut
    När spelaren väljer att starta nytt spel
    Så är brädet tomt och en ny startspelare slumpas

Scenario: Avsluta efter både vinst och oavgjort
    Givet att ett parti precis är slut
    När spelaren väljer att avsluta
    Så avslutas programmet
