# RazorStore

[![Docker CI](https://github.com/elias-kodehode/RazorStoreApp/actions/workflows/docker.yml/badge.svg?branch=master)](https://github.com/elias-kodehode/RazorStoreApp/actions/workflows/docker.yml)

[English](README.md) · **Norsk (bokmål)**

En fullstack-nettbutikk utviklet med **ASP.NET Core Razor Pages, C#, SQL Server, Entity Framework Core og Dapper**.

## Formålet med prosjektet

Hovedformålet med prosjektet var å **lære ASP.NET Core Razor Pages gjennom utviklingen av en komplett, praktisk applikasjon**, fremfor å følge enkeltstående veiledninger. Nettbutikken ga meg muligheten til å utforske serverrendret webutvikling, page handlers, model binding, validering, gjenbrukbare partial views, autentisering, dependency injection og databasestøttet forretningslogikk.

Etter hvert som prosjektet utviklet seg, ble det også en måte å lære relasjonell databasedesign, egen­skrevne SQL-spørringer med Dapper, asynkrone brukergrensesnitt og administrative arbeidsflyter på. Fokuset ligger på å forstå hvordan de ulike delene av en .NET-applikasjon fungerer sammen, og på å forbedre løsningen steg for steg.

> **Prosjektstatus:** Et lærings- og porteføljeprosjekt under utvikling. Kjøp gjennomføres med simulert butikkreditt, ikke ekte betalinger.

## Innhold

- [Funksjonalitet](#funksjonalitet)
- [Teknologistakk](#teknologistakk)
- [Arkitektur](#arkitektur)
- [Database og SQL](#database-og-sql)
- [Autentisering og forretningsregler](#autentisering-og-forretningsregler)
- [Kom i gang](#kom-i-gang)
  - [Hurtigstart med Docker Compose](#alternativ-a--docker-compose-anbefalt-for-å-prøve-applikasjonen)
  - [Lokal .NET-utvikling / Visual Studio](#alternativ-b--lokal-net-utvikling--visual-studio)
- [Utforsk applikasjonen](#utforsk-applikasjonen)
- [Læringsutbytte](#læringsutbytte)
- [Begrensninger og videre utvikling](#begrensninger-og-videre-utvikling)

## Funksjonalitet

### Nettbutikk

- Åpen produktkatalog med bilder, beskrivelser og priser i norske kroner (NOK).
- Søk i produktnavn og beskrivelser, med valgfrie pris- og kategorifiltre.
- Kategorimeny med antall produkter per kategori i hele katalogen. Kategorier importeres fra DummyJSON.
- Prissortering og paginering i databasen (12 produkter per side som standard).
- Søk og filtre lagres i URL-ens query string, slik at søk kan deles og lagres som bokmerker. Tomme filtre og standardverdier utelates ved innsending av filterskjemaet, og aktive filtre og sidenummer beholdes når produkter legges i handlekurven.
- Validering på serveren, melding ved tomme søkeresultater og håndtering av ugyldige sidenumre.
- Produktdetaljer i en Bootstrap-modal som lastes asynkront som en Razor partial view.

### Felles brukergrensesnitt

- Responsiv Bootstrap-navigasjon med sammenleggbar mobilmeny og beskrivende etiketter på mobil.
- Bytte mellom lyst og mørkt tema for både innloggede og anonyme besøkende. Valget lagres i nettleserens `localStorage` og gjenopprettes tidlig ved sidelasting.
- Tilgjengelige navn på kontroller, synlig tastaturfokus og støtte for redusert bevegelse i kortanimasjoner.

### Handlekurv og kjøp

- Innloggede kunder kan legge til produkter, endre antall og fjerne varer.
- En forhåndsvisning av handlekurven kan åpnes fra navigasjonsmenyen uten å forlate gjeldende side.
- En indikator i navigasjonsmenyen viser totalt antall varer i den aktive handlekurven og oppdateres ved sidelasting.
- En egen handlekurvside gir tilgang til fullstendig administrasjon av handlekurven og gjennomføring av kjøp.
- Tilgjengelig butikkreditt, totalsum og gjenstående kreditt vises før kjøpet.
- Gjennomførte kjøp oppretter historiske ordreoppføringer og trekker fra simulert kreditt.
- Kunder kan se sin egen ordrehistorikk og detaljer for enkeltordrer.

### Administrasjon

- Administrasjonspanel med snarveier, samlet salgsverdi, antall ordrer, gjennomsnittlig ordreverdi, antall solgte varer, produktantall og kategoriantall.
- Fordeling av produkter per kategori, visualisert med fremdriftsindikatorer.
- Produktoversikt med funksjoner for opprettelse, redigering og sletting.
- Kundeoversikt og rolleadministrasjon.
- Tildeling av butikkreditt og visning av kunders kjøpshistorikk.
- Ordreoversikt og detaljer for enkeltordrer.
- Ordrestatistikk i ordreoversikten. Administrasjonspanelet beregner statistikken med SQL-aggregering gjennom Dapper.

### Bakgrunnsprosesser og utviklingsdata

- Handlekurver utløper etter fem dager. Relevante handlekurvoperasjoner fornyer utløpstidspunktet.
- En bakgrunnstjeneste sletter utløpte handlekurver med jevne mellomrom.
- Ved oppstart i utviklingsmiljøet kjøres ventende EF Core-migrasjoner automatisk før seeding.
- Ved oppstart i utviklingsmiljøet opprettes roller, en administrator, eksempelprodukter med kategorier, fiktive kunder og historiske ordrer.
- Produktdata hentes fra [DummyJSON](https://dummyjson.com/), mens [Bogus](https://github.com/bchavez/Bogus) genererer syntetiske kunde- og ordredata.

### Containerisering og automatisert verifisering

- Docker Compose kjører webapplikasjonen og SQL Server 2025 Developer i separate Linux-containere.
- Vedvarende databasevolum, helsesjekk for SQL Server og miljøvariabelbasert tilkoblingskonfigurasjon.
- GitHub Actions bygger og smoke-tester hele containeroppsettet uten at utvikleren trenger Docker på egen PC.

## Teknologistakk

| Teknologi | Bruksområde |
| --- | --- |
| C# / .NET 11 | Applikasjonslogikk og moderne språkfunksjoner |
| ASP.NET Core Razor Pages | Serverrendrede sider, handlers, model binding og validering |
| ASP.NET Core Identity | Autentisering og rolleadministrasjon |
| SQL Server | Relasjonell datalagring |
| Entity Framework Core | Migrasjoner, relasjoner, change tracking og lagring |
| Dapper | Egenskrevne, parameteriserte SQL-spørringer for produktdata, kategoriantall, antall varer i handlekurven og ordrestatistikk |
| Bootstrap og Bootstrap Icons | Responsivt design, komponenter og modaler |
| JavaScript / Fetch API | Asynkron forhåndsvisning av produkter og handlekurv, opprydding av filterparametere og lagring av temavalg |
| Bogus / DummyJSON | Demonstrasjonsdata for utviklingsmiljøet |
| Docker / Docker Compose | Reproduserbart lokalt miljø med flere containere |
| GitHub Actions | Kontinuerlig integrasjon og smoke-test av nettbutikken |

## Arkitektur

Applikasjonen skiller mellom presentasjon, forretningslogikk og datatilgang uten å introdusere generelle abstraksjoner for alle operasjoner.

```mermaid
flowchart TD
    Browser[Nettleser / Razor-visninger]
    Pages[Razor PageModels]
    Repo[ProductRepository, BasketRepository og OrderRepository / Dapper]
    Services[Basket-, Order- og UserManagement-tjenester]
    EF[EF Core / AppDbContext]
    Identity[ASP.NET Core Identity]
    SQL[(SQL Server)]

    Browser --> Pages
    Pages --> Repo
    Pages --> Services
    Pages --> EF
    Services --> Repo
    Services --> EF
    Services --> Identity
    Identity --> EF
    Repo -->|Bruker kontekstens databasetilkobling| SQL
    EF --> SQL
```

### Containerarkitektur og kontinuerlig integrasjon

```mermaid
flowchart LR
    Browser["Nettleser / localhost:8080"]
    subgraph Compose["Docker Compose — lokal utvikling"]
        App["razorshoppingapp / ASP.NET Core 11"]
        DB["sqlserver / SQL Server 2025 Developer"]
        Volume[("sqlserver-data")]
        App -->|"Internt nettverk: sqlserver:1433"| DB
        DB --> Volume
    end
    Browser -->|"HTTP / kun localhost"| App
```

- [Dockerfile](RazorShoppingApp/Dockerfile) bruker et flertrinnsbygg med .NET SDK og ASP.NET Core runtime, og kjører applikasjonen uten root-rettigheter.
- [Docker Compose](docker-compose.yml) koordinerer webapplikasjonen og SQL Server, venter på en vellykket helsesjekk av databasen og kobler til vedvarende datalagring. SQL Server-porten publiseres ikke til vertsmaskinen.
- Compose leser et lokalt passord fra `.env` og sender `ConnectionStrings__DefaultConnection` til ASP.NET Core. Miljøvariabler overstyrer filbasert konfigurasjon, slik at det opprinnelige LocalDB-oppsettet fortsatt fungerer.
- I Development-miljøet kjører [Program.cs](RazorShoppingApp/Program.cs) ventende EF Core-migrasjoner før seeding. HTTPS-omdirigering deaktiveres eksplisitt for containeroppsettet som bruker HTTP i Development.
- [Docker CI-arbeidsflyten](.github/workflows/docker.yml) kjøres ved push til `master` og `docker`, samt ved pull requests mot `master`. En GitHub-hostet Ubuntu-runner bygger imaget, starter begge containerne, prøver å hente nettbutikkens forside over HTTP, skriver ut logger og fjerner containere og midlertidig databasevolum selv om et tidligere steg feiler. Dette er kontinuerlig integrasjon (CI), ikke automatisk utrulling til produksjon.

Arbeidsflyten har kjørt vellykket både på Docker-branchen og på master etter sammenslåingen. Smoke-testen kontrollerer at den containeriserte applikasjonen starter og svarer, men erstatter ikke omfattende integrasjons- eller nettlesertester.

### Prosjektstruktur

```text
RazorShoppingApp/
├── Dockerfile          # Flertrinnsbygg for containere
├── Common/             # Felles typer for sortering og paginering
├── Data/               # Databasekonfigurasjon, Identity og seedere
│   └── Repositories/   # Dapper-spørringer for produkter, handlekurv og ordrer
├── Extensions/         # Gjenbrukbare hjelpemetoder, blant annet valutaformat
├── Models/             # Entiteter og lesemodeller for statistikk
├── Pages/
│   ├── Dashboard/      # Administrasjonssider
│   └── Shared/         # Layout og gjenbrukbare partial views
├── Results/            # Typede resultater fra forretningsoperasjoner
├── Services/           # Forretningslogikk og bakgrunnsprosesser
├── wwwroot/            # Stilark, skript og statiske filer
└── Program.cs          # Oppstart, dependency injection og middleware
```

I rotmappen ligger også `docker-compose.yml`, `docker-compose.override.yml`, `docker-compose.dcproj`, `.dockerignore`, `.env.example` og `.github/workflows/docker.yml`.

**PageModels** håndterer forespørsler, validerer inndata og klargjør data for visning. **Services** inneholder forretningsoperasjoner som handlekurvadministrasjon, kredittsjekk og kjøp. **Repositories** samler gjenbrukbare SQL-spørringer. Enkelte sidespesifikke lesespørringer og administrative skriveoperasjoner bruker fortsatt EF Core direkte.

Felles Razor partial views gjør at kunde- og administrasjonssidene kan vise ordrelinjer og ordresammendrag uten å duplisere HTML. Modalene bruker samme serverrendrede tilnærming: JavaScript henter HTML fra en page handler i stedet for å vedlikeholde et eget system for rendring på klienten.

## Database og SQL

### Hybrid datatilgang

I stedet for å erstatte EF Core i hele applikasjonen bruker prosjektet Dapper til lesing av produktdata, kategoriantall, beregning av antall varer i handlekurven og ordrestatistikk i administrasjonspanelet, samtidig som EF Core beholdes for skriveoperasjoner, migrasjoner, Identity og eksisterende relasjonelle spørringer.

Dapper bruker databasetilkoblingen til den scoped EF Core-konteksten. Begge tilnærmingene benytter dermed samme SQL Server-database.

[Produktrepositoryet](RazorShoppingApp/Data/Repositories/ProductRepository.cs) demonstrerer:

- Parameteriserte `LIKE`-spørringer på tvers av flere kolonner.
- Valgfrie pris- og kategorifiltre som kan være `null`.
- Forhåndsdefinerte SQL-sorteringsuttrykk i stedet for vilkårlig SQL fra brukeren.
- Unik produkt-ID som sekundær sorteringsnøkkel for deterministisk paginering.
- Paginering med SQL Servers `OFFSET` / `FETCH NEXT`.
- Dappers `QueryMultipleAsync` for å hente gjeldende side og totalt antall treff i én databaseforespørsel.
- `GROUP BY Category` og `COUNT(*)` for å hente kategorioversikter til både nettbutikken og administrasjonspanelet.
- Totalt produktantall beregnes fra kategorioversikten, slik at en ekstra databasespørring unngås på disse sidene.

Eksempel på filtreringslogikken:

```sql
WHERE (Name LIKE @SearchTerm OR Description LIKE @SearchTerm)
  AND (@MinPrice IS NULL OR Price >= @MinPrice)
  AND (@MaxPrice IS NULL OR Price <= @MaxPrice)
  AND (@Category IS NULL OR Category = @Category)
```

Søkeord, kategorier, priser og pagineringsverdier sendes som parametere. Sorteringssyntaksen velges blant forhåndsdefinerte uttrykk i C#, fordi SQL-nøkkelord ikke kan sendes som vanlige spørringsparametere.

[BasketRepository](RazorShoppingApp/Data/Repositories/BasketRepository.cs) bruker `INNER JOIN`, `SUM` og `COALESCE` til å beregne antall varer i den innloggede kundens aktive handlekurv uten å hente produktentiteter. Utløpte handlekurver utelates, og et tomt resultat gir null varer.

[OrderRepository](RazorShoppingApp/Data/Repositories/OrderRepository.cs) beregner ordrestatistikk til administrasjonspanelet direkte i SQL:

```sql
SELECT
    COUNT(DISTINCT o.Id) AS TotalOrders,
    COALESCE(SUM(oi.Quantity * oi.UnitPrice), 0) AS TotalSales,
    COALESCE(SUM(oi.Quantity), 0) AS TotalItemsSold
FROM Orders AS o
LEFT JOIN OrderItems AS oi ON o.Id = oi.OrderId;
```

`COUNT(DISTINCT ...)` sørger for at hver ordre bare telles én gang etter koblingen mot ordrelinjene. Salgsverdien bruker historiske enhetspriser, og `COALESCE` håndterer tomme resultater. Dapper mapper den ene resultatraden til `OrderStatistics`, som beregner gjennomsnittlig ordreverdi i C#. `CategorySummary` brukes på tilsvarende måte til grupperte produktantall. Disse lesemodellene er ikke EF Core-entiteter.

### Datamodell

```mermaid
erDiagram
    APPLICATION_USER ||--o| BASKET : eier
    APPLICATION_USER ||--o{ ORDER : bestiller
    BASKET ||--o{ BASKET_ITEM : inneholder
    PRODUCT ||--o{ BASKET_ITEM : refereres
    ORDER ||--o{ ORDER_ITEM : inneholder
    PRODUCT ||--o{ ORDER_ITEM : refereres
```

Viktige valg i databasedesignet:

- Produkter lagrer kategorien som en enkel tekstverdi (opptil 100 tegn), uten en egen kategorientitet. Produkter uten kategori får en standardverdi.
- En bruker kan ha én handlekurv og flere ordrer.
- Sammensatte unike indekser forhindrer duplikate produktoppføringer i samme handlekurv eller ordre.
- Pengebeløp lagres med desimalpresisjon (18,2), ikke som flyttall.
- Ordrelinjer lagrer produktnavn og enhetspris på kjøpstidspunktet, slik at historiske kjøpsopplysninger beholdes når produktkatalogen endres.
- Fremmednøkkelbegrensninger beskytter historiske ordrereferanser mot utilsiktet sletting av produkter.

## Autentisering og forretningsregler

ASP.NET Core Identity håndterer autentisering og rollemedlemskap. Administrasjonsområdet er beskyttet av en autorisasjonspolicy som krever administratorrollen. Handlekurv- og ordresidene krever innlogging, og kundespørringer filtreres etter den innloggede brukerens ID.

Administrative operasjoner for kreditt og roller kontrollerer også at brukeren har administratorrollen. Rollefunksjonen forhindrer administratorer i å endre sin egen administratorrolle.

Et kjøp gjennomføres slik:

1. Hent den innloggede kundens aktive handlekurv.
2. Avvis manglende eller tom handlekurv, og kontroller tilgjengelig kreditt.
3. Opprett en ordre med produktnavn, priser og antall fra kjøpstidspunktet.
4. Trekk fra butikkreditt og fjern handlekurven.
5. Lagre endringene samlet med ett kall til EF Cores `SaveChangesAsync`.

Forventede resultater av forretningsoperasjoner representeres med typede result unions, eksempelvis gjennomført kjøp, utilstrekkelig kreditt og tom handlekurv. Page handlers oversetter resultatene til navigasjon eller tilbakemeldinger til brukeren.

En bakgrunnstjeneste bruker sitt eget dependency injection-scope for å rydde opp i utløpte handlekurver med omtrent 30 minutters mellomrom.

## Kom i gang

### Alternativ A — Docker Compose (anbefalt for å prøve applikasjonen)

Kjør hele applikasjonen og SQL Server-databasen i containere. Du trenger ikke separat .NET SDK, LocalDB-installasjon eller manuell databasemigrasjon.

**Forutsetninger:** Git, kjørende Docker Engine eller Docker Desktop med Docker Compose v2 og Linux-containere, en x86-64-maskin som støttes av SQL Server-imaget, tilstrekkelig minne for SQL Server og internettilgang for nedlasting av images, NuGet-pakker og produktdata.

1. Klon prosjektet og gå til rotmappen:

   ```bash
   git clone https://github.com/elias-kodehode/RazorStoreApp.git
   cd RazorStoreApp
   ```

2. Kopier miljøvariabelmalen til en lokal `.env`-fil.

   PowerShell:

   ```powershell
   Copy-Item .env.example .env
   ```

   Bash:

   ```bash
   cp .env.example .env
   ```

   Rediger `.env` og erstatt eksempelverdien for `MSSQL_SA_PASSWORD` med et eget sterkt passord for utviklingsdatabasen. Bruk minst åtte tegn og en kombinasjon av store og små bokstaver, tall og spesialtegn. Unngå tegn som krever escaping i tilkoblingsstrengen eller Compose (for eksempel semikolon, anførselstegn og dollartegn). Den faktiske `.env`-filen er utelatt fra Git og Dockers byggekontekst.

3. Bygg og start begge tjenestene:

   ```bash
   docker compose up --build -d
   ```

4. Åpne **[http://localhost:8080](http://localhost:8080)** når oppstarten er fullført. Første oppstart kan ta lengre tid på grunn av nedlasting av images, opprettelse av databasen og seeding av demonstrasjonsdata.

   For å kontrollere oppstarten eller feilsøke:

   ```bash
   docker compose ps
   docker compose logs -f
   ```

   Trykk Ctrl+C for å avslutte loggvisningen uten å stoppe containerne.

5. Bruk utviklingskontoene som er beskrevet under [Prøv demokontoene](#5-prøv-demokontoene).

**Stopp og omstart:**

```bash
docker compose down
docker compose up -d
```

Det navngitte volumet `sqlserver-data` bevarer databasen når containere opprettes på nytt. Behold samme databasepassord ved gjenbruk av volumet.

For en bevisst nullstilling av demonstrasjonsdatabasen kan du kjøre `docker compose down -v`. **Dette sletter databasevolumet og alle tilhørende data permanent.** Neste oppstart oppretter en ny database med demonstrasjonsdata.

> Dette oppsettet er kun beregnet på lokal utvikling og demonstrasjon. Det bruker HTTP bundet til localhost, SQL Server Developer Edition, en administratortilkobling til utviklingsdatabasen og ferdigopprettede demokontoer. Det skal ikke eksponeres offentlig eller brukes som produksjonsoppsett.

### Alternativ B — Lokal .NET-utvikling / Visual Studio

Det opprinnelige Windows-/LocalDB-oppsettet er fortsatt tilgjengelig. Åpne `RazorShoppingApp.slnx` i en kompatibel Visual Studio-installasjon og velg den vanlige HTTP- eller HTTPS-profilen i stedet for Docker Compose, eller følg CLI-stegene nedenfor.

### Forutsetninger

- .NET 11 SDK som støtter prosjektets target framework og språkfunksjoner.
- En kjørende SQL Server-instans med tillatelse til å opprette eller oppdatere en utviklingsdatabase.
- EF Core CLI-verktøyet (`dotnet-ef`) i en versjon som er kompatibel med EF Core 11.
- Internettforbindelse ved første oppstart for å hente produktdata fra DummyJSON og laste eksterne ressurser.

### 1. Klon prosjektet

```bash
git clone https://github.com/elias-kodehode/RazorStoreApp.git
cd RazorStoreApp
cd RazorShoppingApp
dotnet restore
```

### 2. Konfigurer databasen

Applikasjonen leser tilkoblingsstrengen til SQL Server fra `ConnectionStrings:DefaultConnection`.

Bruk .NET User Secrets til lokal konfigurasjon uten å lagre innloggingsopplysninger i Git. Eksempel for Windows med SQL Server LocalDB:

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" 'Server=(localdb)\MSSQLLocalDB;Database=RazorStoreDev;Trusted_Connection=True;TrustServerCertificate=True'
```

Ved bruk av en annen SQL Server-installasjon må servernavn og autentiseringsinnstillinger tilpasses. Bruk en egen utviklingsdatabase.

### 3. Kjør databasemigrasjoner (valgfritt manuelt steg)

Ved oppstart i Development kjøres ventende migrasjoner nå automatisk. For å håndtere migrasjoner manuelt kan du installere EF Core CLI ved behov, med en versjon som er kompatibel med prosjektets EF Core-pakker:

```bash
dotnet tool install --global dotnet-ef --version 11.0.0
dotnet ef database update
```

Hvis verktøyet allerede er installert, kan versjonen kontrolleres med `dotnet ef --version`.

### 4. Start applikasjonen

```bash
dotnet dev-certs https --trust
dotnet run --launch-profile https
```

Åpne [https://localhost:7069](https://localhost:7069), eller bruk adressen som vises i konsollen.

Ved oppstart i Development-miljøet forsøker applikasjonen automatisk å fylle en tom produktkatalog med opptil 50 produkter med kategorier, opprette 50 fiktive kunder og generere eksempler på historiske kjøp. Eksisterende data kontrolleres før seeding. Antall ordrer vil variere.

For en eksisterende database kjøres kategorimigrasjonen som vanlig. Seederne importerer ikke produktene på nytt dersom katalogen allerede er fylt, så eldre produkter kan forbli ukategoriserte frem til de oppdateres. Ikke slett en eksisterende database bare for å fornye demonstrasjonsdata.

### 5. Prøv demokontoene

Utviklingsadministratoren konfigureres i [IdentitySeeder.cs](RazorShoppingApp/Data/IdentitySeeder.cs). Fiktive kunder konfigureres i [CustomerSeeder.cs](RazorShoppingApp/Data/CustomerSeeder.cs).

Disse seederne inneholder innloggingsopplysninger kun beregnet på lokal demonstrasjon. Ikke gjenbruk disse opplysningene eller gjør en seedet utviklingsinstans offentlig tilgjengelig. En nyregistrert kunde kan trenge butikkreditt fra en administrator før et kjøp kan gjennomføres.

## Utforsk applikasjonen

| Rute | Funksjonalitet |
| --- | --- |
| `/` | Produktkatalog, søk, kategori- og prisfiltre samt paginering |
| `/Basket` | Endring av antall, tilgjengelig kreditt og kjøp |
| `/Orders` | Kundens ordrehistorikk |
| `/Order/{id}` | Detaljer for en kundeordre |
| `/Dashboard` | Administrasjonspanel, salgstall, kategorifordeling og snarveier |
| `/Dashboard/Products` | Produktadministrasjon |
| `/Dashboard/Users` | Bruker- og kredittadministrasjon |
| `/Dashboard/Orders` | Ordrestatistikk og ordreoversikt |
| `/Dashboard/Orders/{id}` | Ordredetaljer for administratorer |

Forslag til gjennomgang:

1. Utforsk nettbutikken uten å logge inn, og prøv søk, kategori- eller prisfiltrering. Bytt tema og last siden på nytt for å se at valget er lagret.
2. Logg inn, legg til et produkt og åpne forhåndsvisningen av handlekurven fra navigasjonsmenyen.
3. Åpne hele handlekurven, kontroller tilgjengelig kreditt og gjennomfør et simulert kjøp.
4. Se den nye ordren i kundens ordrehistorikk.
5. Logg inn som utviklingsadministrator og utforsk administrasjonspanelet, kategorifordelingen, kunder, produkter og ordrestatistikk.

Eksempel på et søk som kan deles:

```text
/?Category=furniture&MinPrice=500&Sorting=PriceAscending
```

### Sentrale kildekodefiler

| Fil | Hva den demonstrerer |
| --- | --- |
| [Pages/Index.cshtml.cs](RazorShoppingApp/Pages/Index.cshtml.cs) | GET/POST-handlers, model binding, validering og paginering |
| [ProductRepository.cs](RazorShoppingApp/Data/Repositories/ProductRepository.cs) | Parameteriserte Dapper-spørringer, kategorigruppering og SQL-paginering |
| [BasketRepository.cs](RazorShoppingApp/Data/Repositories/BasketRepository.cs) | SQL-joins og aggregering av antall varer til indikatoren i navigasjonsmenyen |
| [OrderRepository.cs](RazorShoppingApp/Data/Repositories/OrderRepository.cs) | SQL-aggregering av ordrer og historiske salgstall |
| [Dashboard/Index.cshtml.cs](RazorShoppingApp/Pages/Dashboard/Index.cshtml.cs) | Gjenbruk av repository-spørringer til administrasjonspanelet |
| [Dashboard/Index.cshtml](RazorShoppingApp/Pages/Dashboard/Index.cshtml) | Responsive statistikkort og kategorifordeling |
| [theme.js](RazorShoppingApp/wwwroot/js/theme.js) | Lagring av temavalg i nettleseren |
| [BasketService.cs](RazorShoppingApp/Services/BasketService.cs) | Handlekurvens livssyklus, eierskap og antallshåndtering |
| [OrderService.cs](RazorShoppingApp/Services/OrderService.cs) | Kjøpsregler og lagring av ordrer |
| [BasketCleanerService.cs](RazorShoppingApp/Services/BasketCleanerService.cs) | Bakgrunnsprosesser med hosted services |
| [_BasketPreview.cshtml](RazorShoppingApp/Pages/Shared/_BasketPreview.cshtml) | Gjenbrukbart, serverrendret modalinnhold |
| [AppDbContext.cs](RazorShoppingApp/Data/AppDbContext.cs) | Entitetsrelasjoner, begrensninger og desimalpresisjon |
| [Program.cs](RazorShoppingApp/Program.cs) | Migrasjoner, seeding og miljøspesifikk oppstart |
| [Dockerfile](RazorShoppingApp/Dockerfile) | Flertrinnsbygg og kjøring uten root-rettigheter |
| [docker-compose.yml](docker-compose.yml) | Containernettverk, helsesjekk og vedvarende datalagring |
| [docker.yml](.github/workflows/docker.yml) | Automatisert containerbygg og HTTP-smoke-test |

## Læringsutbytte

Prosjektet demonstrerer praktisk erfaring med:

| Område | Hva jeg har utforsket |
| --- | --- |
| Razor Pages | GET/POST-handlers, routing, model binding, Tag Helpers, validering, layouts og partial views |
| C# | Async/await, LINQ, records, result unions, generics og extension methods |
| SQL | Parameterbinding, valgfrie filtre, sortering, `GROUP BY`, joins, telling av unike verdier, aggregering, paginering og flere resultatsett |
| EF Core | Entitetsrelasjoner, migrasjoner, begrensninger, change tracking og lagring |
| Applikasjonsdesign | Dependency injection, scoped services, repositories og skille mellom forretningslogikk og presentasjon |
| Sikkerhet | Identity, rollebasert tilgang, eierskapskontroller, antiforgery-beskyttede skjemaer og parameterisert SQL |
| Frontend | Responsiv Bootstrap-navigasjon, tilgjengelige kontroller, lagring av temavalg og asynkront, serverrendret modalinnhold |
| Bakgrunnsprosesser | Hosted services, cancellation og scoped databasetilgang |
| Containerisering | Docker-images, flertrinnsbygg, Compose-nettverk, helsesjekker, volumer og konfigurasjonsprioritet |
| Kontinuerlig integrasjon | GitHub Actions, Linux-runnere, HTTP-smoke-tester, logging og opprydding |

En viktig arkitektonisk lærdom er at teknologivalg bør løse konkrete problemer. Dapper ble introdusert for å lære SQL direkte, ikke fordi EF Core måtte erstattes. Gjenbrukbare spørringer for produkter, handlekurver og ordrer ble samlet i egne repositories, mens eksisterende forretningsoperasjoner ble beholdt i services.

## Begrensninger og videre utvikling

Dette er et læringsprosjekt under utvikling. Muligheter for videre arbeid inkluderer:

- Utvide den automatiserte verifiseringen utover dagens Docker-smoke-test til SQL-spørringer, autorisasjon, kjøp og bevaring av data ved omstart.
- Bedre håndtering av samtidige oppdateringer av handlekurver og kjøp.
- En brukervennlig løsning for sletting eller arkivering av produkter som er referert i historiske ordrer.
- Utvide administrasjonspanelet med nylige ordrer, kundeantall, bestselgere og salgstrender.
- Legge til kategoriredigering i administrative produktskjemaer og forbedre kategorihåndteringen.
- Videre forbedring av kundens ordrehistorikk.
- Bedre feilhåndtering i modaler og asynkron oppdatering av handlekurvindikatoren uten sidelasting.
- Videreføring av en påbegynt handling for å legge til en vare etter innlogging.
- Flere Dapper-spørringer for relasjonelle joins og rapportering.
- Produksjonsklare løsninger for e-post, hemmeligheter, utrulling og betalingsintegrasjon.

Applikasjonen benytter fiktive data og simulert butikkreditt. Den håndterer ikke ekte betalinger, vareutsendelse eller lagerstyring på produksjonsnivå.

---

Utviklet som et praktisk prosjekt for å lære Razor Pages og bygge kompetanse innen fullstack-utvikling med .NET.
