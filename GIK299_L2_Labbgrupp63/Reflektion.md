# Reflektion – Labb 2

Vi valde att använda en array med 31 element eftersom maj har 31 dagar. Varje element i arrayen motsvarar temperaturen för en dag.

En nackdel med arrayer är att de har en fast storlek. Om Disa vill analysera flera månader eller lägga till fler dagar i efterhand behöver vi skapa en större array och kopiera över den gamla datan. Det kan göra programmet svårare att utveckla.

En bättre lösning för större mängder data skulle kunna vara att använda en lista (List), eftersom den kan ändra storlek under programmets gång. Det gör det enklare att lägga till och ta bort temperaturer.

Vid sorteringen valde vi att kopiera arrayen så att originaldatan inte förändras. På så sätt behåller vi kopplingen mellan datum och temperatur även efter sorteringen. 