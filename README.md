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

## AI Assistance

Pri vyvoji projektu byla vyuzita umela inteligence pro:

- vysvetleni prace s Open-Meteo API
- navrh struktury programu
- kontrolu a opravu chyb v kodu
- generovani dokumentace README
- vysvetleni prace s JSON a HttpClient

## Pouzite prompty

### 1. Vysvetleni API
Vysvetli mi, jak funguje Open-Meteo API v C#. Ukaz mi priklad pouziti HttpClientu a vysvetli jednotlive casti kodu.

### 2. Prace s JSON
Jak v C# prevedu JSON odpoved z API do trid a recordu pomoci System.Text.Json?

### 3. Asynchronni programovani
Vysvetli mi pouziti async a await v C# na prikladu nacitani dat z internetoveho API.

### 4. Osetreni chyb
Jak spravne pouzit try-catch pri komunikaci s API a pri ukladani dat do souboru?

### 5. Kontrola kodu
Projdi muj kod a upozorni me na chyby, spatne praktiky nebo mista vhodna k vylepseni.

### 6. Navrh funkcionality
Navrhni funkce, ktere by mohly rozsirit konzolovou aplikaci pro pocasi.

### 7. Vytvoreni README
Napis README.md pro konzolovou aplikaci v C#. README ma obsahovat popis projektu, technologie, navod ke spusteni a ukazku pouziti.

### 8. Refaktoring kodu
Jak mohu zjednodusit a zprehlednit muj kod bez zmeny funkcionality?

### 9. Dokumentace kodu
Vygeneruj XML komentare a dokumentaci pro moje tridy a metody.

### 10. Debugovani
Najdi mozne chyby v mem programu a navrhni zpusoby jejich opravy.