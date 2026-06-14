# WeatherCLI

WeatherCLI je jednoducha konzolova aplikace v C#, ktera nacita pocasi z verejneho API Open-Meteo.

## Co aplikace umi

- vyhledat mesto pomoci Open-Meteo geocoding API
- zobrazit aktualni teplotu, vitr a stav pocasi
- zobrazit predpoved na 1 az 7 dni
- pamatovat si historii hledanych mest
- ulozit posledni vysledek do souboru `last-weather.txt`

## Pouzite technologie

- C# a .NET
- `HttpClient` pro komunikaci s API
- `async` / `await` pro asynchronni nacitani dat
- `System.Text.Json` pro prevod JSON odpovedi do trid a recordu
- `try-catch` pro osetreni chyb internetu, API a ukladani souboru

## Spusteni

V terminalu ve slozce projektu:

```bash
dotnet run --project WeatherCLI
```

## Prikazy v aplikaci

```text
search <mesto>   - najde aktualni pocasi
forecast <dny>   - ukaze predpoved pro posledni mesto, 1 az 7 dni
history          - ukaze historii hledani
save             - ulozi posledni pocasi do souboru
help             - ukaze prikazy
exit             - ukonci aplikaci
```

## Priklad pouziti

```text
WEATHER > search Prague
WEATHER > forecast 3
WEATHER > history
WEATHER > save
WEATHER > exit
```

## Poznamka k API

Aplikace pouziva Open-Meteo, ktere nevyzaduje API klic.
