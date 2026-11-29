# Graslanden Refactor

*Graslanden* is een bestaande C#-toepassing waarmee vegetatie op de HOGENT-campussen wordt geïnventariseerd. Het is een single-user desktopapp die enkel werkt op Windows (WPF, SQL Server Express...)

![16 bit grasland](grasland.png)


## Opdracht

**Je zal de bestaande codebase omtoveren tot een schaalbare cross-platform Web API.**

### Database
- Zet PostgreSQL op in Docker. 
- Refactor de persistentielaag om PostgreSQL te gebruiken met Dapper of EF Core.
- Respecteer de geest van de bestaande repository-interfaces, maar voeg functionaliteit toe waar nodig. 
- Data files beschikbaar in `GraslandenSln.Presentatie` (**presenta**tie)

### Logica

- Een deel van de domeinlogica is verdwaald en zit in de code-behind van de WPF-schermen Verken, inventariseer en verplaats die naar `Domein`. 
- Overweeg het schrijven van een paar nuttige unit tests.
- Daarna verwijder je beide UI-projecten.

### API

- Ontwerp zelf je resource endpoints, request- en response-contracten en foutafhandeling.
- Hergebruik niet gewoon de bestaande DTO's voor de API. Wees er kritisch over.

### Dubbele waarnemingen

- Twee waarnemers registreren dezelfde plant op hetzelfde grasland. Wat doet het systeem?
    - Vandaag is er geen echte bescherming, misschien toont de opzoeking per jaar stilzwijgend slechts één waarneming...
- Bedenk en implementeer een oplossing voor het probleem
    - Wat is "identiek"? Dezelfde dag of hetzelfde jaar? Andere properties?
    - Wat gebeurt er als een dubbel ingezonden wordt? Passende HTTP-response?
    - Een controle in C# alleen volstaat niet: twee gelijktijdige identieke requests kunnen erdoor glippen. Ook de database moet de regel garanderen.
    - Uitgaande API-contracten moeten steeds duidelijk maken over welke records (id) het gaat.

### Out of scope

- Echte authenticatie en autorisatie zijn volledig out-of-scope! Waarnemers zijn een veld `waarnemer` (e-mail) in je contract.
- Nieuwe UI. Je mag natuurlijk een React UI (vibe) coden, maar de punten staan op de backend. 

## Op te leveren

- [ ] Korte "ontwerpnota" vóór je code schrijft (resources, voorbeeldpayloads, foutcodes en hoe je met dubbels zal omgaan). **Vul de sectie onderaan dit document in!**
- [ ] Dit repo met jouw aangepaste codebase.
- [ ] Unit tests voor de logica en de regels rond dubbels.
- [ ] Leg uit hoe ik jouw systeem kan testen (alles over de API, ook dubbels) **Vul de sectie onderaan dit document in!**

## Indienen

Je dient in door dit repo te pushen. De laatste push voor de deadline telt.

> [!CAUTION]
> Je kan en mag AI gebruiken, maar probeer het verschil tussen gebruik en misbruik in te zien.


# Ontwerpnota

> [!IMPORTANT]
> Hier komt jouw design doc / nota.
> De essentie kan je vertellen in 2 paragrafen, paar bullet points en paar API-contracten. Ik zal geen 10 pagina's AI slop lezen.

# Hoe Testen

> [!IMPORTANT]
> Hier komt jouw uitleg over hoe te testen.

Ik ben bereid het volgende te doen (dit is geen to-dolijst!)

- SQL-script uitvoeren op lege database
- connectionstring aanpassen
- solution runnen
- een scenario doorlopen met API-calls
- `docker compose up` uitvoeren

Ik ben *niet* bereid

- Zelf uit te zoeken hoe ik data in jouw systeem krijg
- Een gebroken solution te debuggen en te fixen
