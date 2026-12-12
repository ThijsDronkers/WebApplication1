# Portfolio: ASP.NET Core API + React

Mijn portfoliosite. De **API** (ASP.NET Core) ondersteunt volledige CRUD voor **projecten** en **blogposts**, met inloggen via cookies en rollen. De **frontend** (React + Vite) toont de projecten en blogposts en laat Editors en Admins ze beheren. Alles draait lokaal met Docker Compose en online op Azure Container Apps.

## Technieken

- .NET 10, ASP.NET Core Web API (controllers)
- ASP.NET Core Identity met rollen `Gast`, `Editor` en `Admin`, ingelogd via een HttpOnly-cookie
- Entity Framework Core 10 met SQL Server (lokaal LocalDB of een container, online Azure SQL Database)
- React 19 + Vite 7 + React Router (JavaScript)
- Docker (nginx voor de frontend), Docker Compose, GitHub Actions, Azure Container Apps
- Swagger UI via Swashbuckle.AspNetCore (alleen in Development)

## Architectuur

```mermaid
flowchart LR
    B[Browser] -->|HTTPS| W["web: nginx + React-build<br/>(publiek)"]
    W -->|/api/*| A["api: ASP.NET Core<br/>(intern)"]
    A -->|EF Core| D[(SQL Server / Azure SQL)]
    GH[GitHub Actions] -->|images| R[Azure Container Registry]
    R --> W
    R --> A
    GH -->|EF-migratiebundle| D
```

- De browser praat **alleen met de web-container** (zelfde origin). nginx stuurt `/api/...` door naar de API. Daardoor is er geen CORS nodig en werken de cookies gewoon.
- Tijdens het ontwikkelen doet de **Vite-proxy** (`frontend/vite.config.js`) hetzelfde als nginx.
- De API is online **niet publiek**: alleen de web-container kan haar bereiken (interne ingress).

| Map | Inhoud |
|---|---|
| `WebApplication1/` | API (controllers, services, EF Core, Identity, migraties, Dockerfile) |
| `WebApplication1.Tests/` | xUnit-integratietests met `WebApplicationFactory` |
| `frontend/` | React-app, Dockerfile en nginx-configuratie |
| `frontend/src/api/` | Alle API-aanroepen: `client.js` (fetch, cookies, CSRF, fouten), `auth.js`, `projects.js`, `blogposts.js` |
| `frontend/src/auth/AuthContext.jsx` | Wie is er ingelogd? Vraagt na een refresh `GET /api/auth/me` op |
| `frontend/src/useLoad.js` | Data ophalen met laad-/fout-/niet-gevonden-status en `AbortController` |
| `compose.yaml` | Lokaal: SQL Server + API + web, met named volume `portfolio-data` |
| `.github/workflows/ci-cd.yml` | Tests + React-build → images naar ACR → Azure bijwerken |

## Snel starten

### Optie A: alles in Docker (aanbevolen)

```bash
cp .env.example .env        # vul zelf een sterk MSSQL_SA_PASSWORD in
docker compose up -d --build
```

Open <http://localhost:8080>. De API voert bij het starten zelf de migraties uit (`Database__MigrateOnStartup=true`, alleen in compose). Wil je lokaal een Editor of Admin, vul dan de `SEED_...`-regels in `.env` in en start de API opnieuw (`docker compose up -d api`).

Stoppen zonder data te verliezen: `docker compose down`. De data staat in het named volume `portfolio-data`. Pas met `docker compose down -v` wordt de data echt verwijderd.

### Optie B: API en Vite los (voor ontwikkelen)

```bash
dotnet ef database update --project WebApplication1     # eenmalig / na nieuwe migratie
dotnet run --project WebApplication1 --launch-profile http   # API op http://localhost:5132

cd frontend
cp .env.example .env.local   # VITE_API_TARGET=http://localhost:5132 (geen geheim)
npm install
npm run dev                  # http://localhost:5173
```

## Pagina's in de React-app

| Route | Wie | Inhoud |
|---|---|---|
| `/` | iedereen | Home |
| `/projects`, `/blogposts` | iedereen | Lijst (met laad-, fout- en "nog geen items"-melding) |
| `/projects/:id`, `/blogposts/:id` | iedereen | Detail. Onbekend id → "niet gevonden". Editor/Admin ziet *Wijzigen* en *Verwijderen* (met bevestiging) |
| `/projects/nieuw`, `/projects/:id/bewerken` (idem blogposts) | Editor/Admin | Formulier met validatie in de browser én fouten per veld van de API |
| `/login`, `/register` | iedereen | Inloggen / registreren (nieuw account = rol **Gast**) |
| `*` | iedereen | 404-pagina voor onbekende routes |

**Race conditions:** `useLoad` maakt per verzoek een `AbortController`. Ga je snel van `/projects/1` naar `/projects/2`, dan wordt het verzoek voor 1 afgebroken, zodat er nooit een oud antwoord op het scherm komt.

**401 en 403 in de UI:** `ErrorMessage.jsx` legt uit wat er aan de hand is: *401 = niet ingelogd* (met link naar inloggen), *403 = wel ingelogd, maar geen Editor/Admin-rol*. De knoppen voor beheer worden alleen aan Editor/Admin getoond, maar de echte controle zit in de API (`[Authorize(Roles = "Editor,Admin")]`).

## Cookies en CSRF

- Na het inloggen zet de API de cookie **`Portfolio.Session`** met `HttpOnly` (JavaScript kan hem niet lezen), `SameSite=Lax` en buiten Development **`Secure`** (alleen via HTTPS).
- De frontend bewaart **niets** in `localStorage` of `sessionStorage`: geen token en geen wachtwoord. Na een refresh vraagt `AuthContext` met `GET /api/auth/me` op wie er bij de cookie hoort.
- `fetch` gebruikt `credentials: "include"`, zodat de cookie wordt meegestuurd.
- Een API stuurt geen redirect naar een loginpagina. `OnRedirectToLogin`/`OnRedirectToAccessDenied` geven daarom gewoon **401** en **403**.
- **CSRF-bescherming:** omdat de browser de cookie automatisch meestuurt, zou een andere website namens jou een POST kunnen doen. Daarom:
  1. `GET /api/security/csrf` geeft een token en zet een tweede HttpOnly-cookie `Portfolio.Antiforgery`.
  2. `client.js` stuurt bij elke `POST`, `PUT` en `DELETE` dat token mee in de header **`X-CSRF-TOKEN`**.
  3. Het globale filter `AutoValidateAntiforgeryTokenAttribute` controleert header + cookie. Ontbreekt de header → **400**.
  Een andere website kan de header niet invullen, want die kan het token niet lezen.
- **Data Protection-sleutels** (waarmee cookies worden versleuteld) staan in de database (tabel `DataProtectionKeys`). Daardoor blijft iemand ingelogd als er een nieuwe container-versie wordt uitgerold.
- Geheimen (databasewachtwoord, seed-accounts) komen uit configuratie: User Secrets of `.env` lokaal, en GitHub- en Azure-secrets online. `.env` staat in `.gitignore`; alleen `.env.example` (zonder echte waarden) staat in Git.

## Vereisten

- .NET 10 SDK
- SQL Server LocalDB (wordt meegeleverd met de Visual Studio-workload *ASP.NET and web development*)
- EF Core CLI:

```bash
dotnet tool install --global dotnet-ef
```

Als `dotnet-ef` al geïnstalleerd is (of gebruik de lokale tool: `dotnet tool restore`):

```bash
dotnet tool update --global dotnet-ef
```

## API-stijl en codestructuur

Ik heb gekozen voor **controllers** met een **gelaagde structuur**. HTTP-afhandeling, applicatielogica en datatoegang zijn van elkaar gescheiden:

| Map | Inhoud | Verantwoordelijkheid |
|---|---|---|
| `Controllers` | `ProjectsController`, `BlogpostsController`, `AuthController` | HTTP-afhandeling, routes, authenticatie en statuscodes |
| `Services` | Project- en blogpostservices | Applicatielogica en omzetting tussen entiteit en DTO |
| `Data` | `PortfolioDBContext`, seeders | Datatoegang, rollen en lokale gebruikers |
| `Entities` | `Project`, `Blogpost` | EF Core-entiteiten |
| `Dtos` | Request- en response-DTO's | Gegevens die de API ontvangt en terugstuurt |
| `Migrations` | EF Core-migrations | Database- en Identity-tabellen |

## Database instellen

De connection string staat in `WebApplication1/appsettings.json` onder `ConnectionStrings:DefaultConnection`:

```text
Server=(localdb)\\MSSQLLocalDB;Database=PortfolioDb;Trusted_Connection=True;TrustServerCertificate=True
```

Voer vanuit de repository-root de bestaande migrations uit:

```bash
dotnet ef database update --project WebApplication1 --startup-project WebApplication1
```

Dit maakt onder andere de volgende tabellen aan:

- `Projects`
- `Blogposts`
- `AspNetUsers`
- `AspNetRoles`
- `AspNetUserRoles`
- `AspNetUserClaims`
- `AspNetRoleClaims`
- `AspNetUserLogins`
- `AspNetUserTokens`

Nieuwe migrations kunnen worden aangemaakt met:

```bash
dotnet ef migrations add NaamVanDeMigration --project WebApplication1 --startup-project WebApplication1
dotnet ef database update --project WebApplication1 --startup-project WebApplication1
```

## Lokale gebruikers en rollen

Bij het opstarten maakt de applicatie de rollen `Gast`, `Editor` en `Admin` aan. Een nieuwe gebruiker die via de API registreert, krijgt automatisch de rol `Gast`.

De applicatie kan ook automatisch een lokale Editor en Admin aanmaken. Stel daarvoor user secrets in vanuit de repository-root:

```bash
dotnet user-secrets set "Seed:EditorEmail" "editor@localhost.test" --project WebApplication1
dotnet user-secrets set "Seed:EditorPassword" "<kies-zelf-een-wachtwoord>" --project WebApplication1
dotnet user-secrets set "Seed:AdminEmail" "admin@localhost.test" --project WebApplication1
dotnet user-secrets set "Seed:AdminPassword" "<kies-zelf-een-wachtwoord>" --project WebApplication1
```

Deze gegevens worden niet in de repository opgeslagen. De gebruikers worden bij het opstarten aangemaakt als ze nog niet bestaan.

Een gewone gebruiker maak je aan met:

```http
POST /api/auth/register
Content-Type: application/json
```

```json
{
  "email": "gebruiker@localhost.test",
  "password": "<wachtwoord>"
}
```

Inloggen gaat via:

```http
POST /api/auth/login
Content-Type: application/json
```

```json
{
  "email": "editor@localhost.test",
  "password": "<wachtwoord>"
}
```

## Applicatie starten

Voer vanuit de repository-root uit:

```bash
dotnet run --project WebApplication1
```

Open daarna Swagger UI via de URL die in de console verschijnt, bijvoorbeeld:

```text
http://localhost:5132/swagger
```

Of start met het HTTPS-profiel:

```bash
dotnet run --project WebApplication1 --launch-profile https
```

Het poortnummer staat ook in de console bij `Now listening on`.

## Endpoints

| Methode | Route | Beschrijving |
|---|---|---|
| POST | `/api/auth/register` | Gebruiker registreren als `Gast` |
| POST | `/api/auth/login` | Inloggen |
| POST | `/api/auth/logout` | Uitloggen |
| GET | `/api/auth/me` | E-mail en rollen van de ingelogde gebruiker; `401` als niemand ingelogd is |
| GET | `/api/security/csrf` | CSRF-token voor de `X-CSRF-TOKEN`-header |
| GET | `/api/projects` | Alle projecten opvragen |
| GET | `/api/projects/{id}` | Eén project opvragen |
| POST | `/api/projects` | Project aanmaken; rol `Editor` of `Admin` vereist |
| PUT | `/api/projects/{id}` | Project wijzigen; rol `Editor` of `Admin` vereist |
| DELETE | `/api/projects/{id}` | Project verwijderen; rol `Editor` of `Admin` vereist |
| GET | `/api/blogposts` | Alle blogposts opvragen |
| GET | `/api/blogposts/{id}` | Eén blogpost opvragen |
| POST | `/api/blogposts` | Blogpost aanmaken; rol `Editor` of `Admin` vereist |
| PUT | `/api/blogposts/{id}` | Blogpost wijzigen; rol `Editor` of `Admin` vereist |
| DELETE | `/api/blogposts/{id}` | Blogpost verwijderen; rol `Editor` of `Admin` vereist |

## Route-overzicht en tests

De tien CRUD-routes bestaan uit vijf routes voor projecten en dezelfde vijf routes voor blogposts. De registratie- en loginroutes staan onderaan.

| Route | Toegang | Relevante testnaam/-namen | Verwacht resultaat |
|---|---|---|---|
| `GET /api/projects` | Iedereen | `GetAll_ZonderInloggen_Geeft200` | `200 OK` |
| `GET /api/projects/{id}` | Iedereen | `GetById_BestaandId_Geeft200`, `GetById_OnbekendId_Geeft404` | `200 OK` bij bestaand ID; `404 Not Found` bij onbekend ID |
| `POST /api/projects` | Editor of Admin | `Post_ZonderInloggen_Geeft401`, `Post_AlsGast_Geeft403`, `Post_AlsEditor_Geeft201_EnProjectBestaat`, `Post_AlsAdmin_Geeft201`, `Post_OngeldigeInvoer_Geeft400` | `401 Unauthorized` zonder login; `403 Forbidden` als Gast; `201 Created` als Editor/Admin; `400 Bad Request` bij ongeldige JSON |
| `PUT /api/projects/{id}` | Editor of Admin | `Put_ZonderInloggen_Geeft401`, `Put_AlsGast_Geeft403`, `Put_AlsEditor_Geeft204_EnProjectIsAangepast`, `Put_AlsAdmin_Geeft204`, `Put_OnbekendId_Geeft404` | `401 Unauthorized` zonder login; `403 Forbidden` als Gast; `204 No Content` bij geldig ID als Editor/Admin; `404 Not Found` bij onbekend ID |
| `DELETE /api/projects/{id}` | Editor of Admin | `Delete_ZonderInloggen_Geeft401`, `Delete_AlsGast_Geeft403`, `Delete_AlsEditor_Geeft204_EnProjectIsWeg`, `Delete_AlsAdmin_Geeft204`, `Delete_OnbekendId_Geeft404` | `401 Unauthorized` zonder login; `403 Forbidden` als Gast; `204 No Content` bij geldig ID als Editor/Admin; `404 Not Found` bij onbekend ID |
| `GET /api/blogposts` | Iedereen | `GetAll_ZonderInloggen_Geeft200` in `BlogpostsTests` | `200 OK` |
| `GET /api/blogposts/{id}` | Iedereen | `GetById_BestaandId_Geeft200`, `GetById_OnbekendId_Geeft404` in `BlogpostsTests` | `200 OK` bij bestaand ID; `404 Not Found` bij onbekend ID |
| `POST /api/blogposts` | Editor of Admin | `Post_ZonderInloggen_Geeft401`, `Post_AlsGast_Geeft403`, `Post_AlsEditor_Geeft201_EnBlogpostBestaat`, `Post_AlsAdmin_Geeft201`, `Post_OngeldigeInvoer_Geeft400` in `BlogpostsTests` | `401 Unauthorized` zonder login; `403 Forbidden` als Gast; `201 Created` als Editor/Admin; `400 Bad Request` bij ongeldige JSON |
| `PUT /api/blogposts/{id}` | Editor of Admin | `Put_ZonderInloggen_Geeft401`, `Put_AlsGast_Geeft403`, `Put_AlsEditor_Geeft204_EnBlogpostIsAangepast`, `Put_AlsAdmin_Geeft204`, `Put_OnbekendId_Geeft404` in `BlogpostsTests` | `401 Unauthorized` zonder login; `403 Forbidden` als Gast; `204 No Content` bij geldig ID als Editor/Admin; `404 Not Found` bij onbekend ID |
| `DELETE /api/blogposts/{id}` | Editor of Admin | `Delete_ZonderInloggen_Geeft401`, `Delete_AlsGast_Geeft403`, `Delete_AlsEditor_Geeft204_EnBlogpostIsWeg`, `Delete_AlsAdmin_Geeft204`, `Delete_OnbekendId_Geeft404` in `BlogpostsTests` | `401 Unauthorized` zonder login; `403 Forbidden` als Gast; `204 No Content` bij geldig ID als Editor/Admin; `404 Not Found` bij onbekend ID |
| `POST /api/auth/register` | Iedereen | `Register_GeldigeInvoer_Geeft200`, `Register_BestaandEmail_Geeft400`, `Register_ZwakWachtwoord_Geeft400`, `Register_NieuweGebruiker_KrijgtRolGast` | `200 OK` bij geldige registratie; `400 Bad Request` bij bestaand e-mailadres of zwak wachtwoord |
| `POST /api/auth/login` | Geregistreerde gebruiker | `Login_GoedWachtwoord_Geeft200`, `Login_FoutWachtwoord_Geeft401` | `200 OK` bij correcte gegevens; `401 Unauthorized` bij verkeerd wachtwoord |
| `GET /api/auth/me` | Ingelogde gebruiker | `Me_NaInloggen_GeeftEmailEnRolGast`, `Me_NietIngelogd_Geeft401` | `200 OK` met e-mail en rollen; `401` zonder login |
| `POST /api/auth/logout` | Ingelogde gebruiker | `Logout_DaarnaIsMeWeer401` | `204 No Content`, daarna `/me` weer `401` |
| CSRF (alle schrijfroutes) | - | `Schrijfactie_ZonderCsrfToken_Geeft400` | `400 Bad Request` zonder `X-CSRF-TOKEN` |

## Tests uitvoeren

Voer alle tests uit vanuit de repository-root:

```bash
dotnet test
```

De integratietests gebruiken een aparte LocalDB-database:

```text
Server=(localdb)\\MSSQLLocalDB;Database=PortfolioDb_Test;Trusted_Connection=True;TrustServerCertificate=True
```

De testfactory verwijdert en maakt deze testdatabase opnieuw aan met de migrations. De echte database `PortfolioDb` wordt niet gebruikt door de tests. Parallel uitvoeren van testklassen is uitgeschakeld, omdat de testklassen dezelfde testdatabase gebruiken.

Specifieke testklassen uitvoeren:

```bash
dotnet test --filter "FullyQualifiedName~AuthTests"
dotnet test --filter "FullyQualifiedName~ProjectsTests"
dotnet test --filter "FullyQualifiedName~BlogpostsTests"
```

Tests uitvoeren zonder opnieuw te bouwen:

```bash
dotnet test --no-build
```

De testclient (`CreateApiClient()` in `TestApiFactory.cs`) gebruikt `CsrfHandler.cs`: die haalt vóór elke schrijfactie een CSRF-token op, net als `client.js` in React. In GitHub Actions bestaat LocalDB niet. Daar zet de workflow `TEST_CONNECTION_STRING` naar een tijdelijke SQL Server-container.

## Docker

| Bestand | Wat |
|---|---|
| `WebApplication1/Dockerfile` | Multi-stage: bouwen met `dotnet/sdk:10.0`, draaien op `dotnet/aspnet:10.0` als niet-root gebruiker op poort 8080 |
| `frontend/Dockerfile` | Multi-stage: `npm ci` + `npm run build` met Node 22, daarna alleen `dist/` in `nginx-unprivileged` |
| `frontend/nginx/default.conf.template` | Serveert de React-build, stuurt `/api/` door naar `${API_ORIGIN}`, en geeft bij een onbekend pad `index.html` (zodat `/projects/3` na een refresh werkt) |
| `compose.yaml` | `db` (SQL Server 2022, healthcheck, named volume `portfolio-data`), `api` (wacht tot `db` gezond is), `web` (poort 8080) |

## CI/CD met GitHub Actions

`.github/workflows/ci-cd.yml` heeft drie jobs, die na elkaar draaien:

1. **verify**: `dotnet test` (tegen een SQL Server-servicecontainer) en `npm ci && npm run build`. **Faalt één test of de build, dan draaien `publish` en `deploy` niet.**
2. **publish** (alleen op `master` en alleen als `ENABLE_AZURE_DEPLOYMENT=true`): bouwt beide images en pusht ze naar Azure Container Registry met de commit-SHA als tag.
3. **deploy**: maakt een EF-migratiebundle en voert die uit op Azure SQL (alleen nieuwe migraties, de data blijft staan). Daarna zet het beide Container Apps op de nieuwe image.

Inloggen bij Azure gaat via **OIDC** (`azure/login`): er staat geen Azure-wachtwoord in de YAML. Het SQL-wachtwoord in de `verify`-job hoort bij een tijdelijke testcontainer die na de job verdwijnt. Het is dus geen echt geheim.

## Publiceren op Azure

**Live:** <https://ca-portfolio-web.ashybay-d0250ae3.switzerlandnorth.azurecontainerapps.io>

### Hoe het is ingericht

Een Azure for Students-abonnement mag alleen in een paar regio's resources maken (Germany West Central, Norway East, Denmark East, Austria East, Switzerland North). Niet elke dienst was in elke regio beschikbaar. Daarom:

| Resource | Naam | Regio | Instellingen |
|---|---|---|---|
| Resource group | `rg-portfolio` | Germany West Central | |
| Container Registry | `portfoliothijs07ec06` | Germany West Central | Basic, admin-account uit |
| Container Apps environment | `cae-portfolio` | Switzerland North | Workload profiles (Consumption) |
| API Container App | `ca-portfolio-api` | Switzerland North | **interne** ingress, poort 8080, 0–1 replica |
| Web Container App | `ca-portfolio-web` | Switzerland North | **publieke** HTTPS-ingress (HTTP → HTTPS), poort 8080, 0–1 replica |
| Azure SQL server + database | `sql-portfolio-07ec06-aus` / `PortfolioDb` | Austria East | Basic (5 DTU, 2 GB), TLS 1.2 |
| Managed identity `id-portfolio-acrpull` | | | `AcrPull` op de registry; de apps halen hiermee hun images op |
| Managed identity `id-portfolio-github` | | | Federated credential voor GitHub (OIDC), `Contributor` op de resource group, `AcrPush` op de registry |

Germany West Central nam geen nieuwe SQL-servers aan. Daar kon ook geen gewone Container Apps-omgeving meer bij. De eerste omgeving werd een "express"-omgeving, en die ondersteunt geen managed identity voor de registry.

**API-configuratie (Container App):**
- secret `db-connection` (de connectionstring) → env `ConnectionStrings__DefaultConnection=secretref:db-connection`
- `ASPNETCORE_ENVIRONMENT=Production` → cookies krijgen `Secure`
- `ASPNETCORE_FORWARDEDHEADERS_ENABLED=true` → de ingress beëindigt HTTPS; zo weet de API dat het verzoek HTTPS was. Dat is veilig, omdat de API alleen intern bereikbaar is.

**SQL-firewall:** regel "Allow Azure services" (0.0.0.0), zodat de Container Apps erbij kunnen. Er is geen regel voor het hele internet. De workflow maakt per run een tijdelijke regel voor het IP van de runner en verwijdert die daarna weer.

### GitHub

- Environment **`azure`**, alleen te gebruiken vanaf `master`.
- Variables: `AZURE_CLIENT_ID` (de client-id van `id-portfolio-github`), `AZURE_TENANT_ID`, `AZURE_SUBSCRIPTION_ID`, `RESOURCE_GROUP`, `ACR_NAME`, `ACR_LOGIN_SERVER`, `API_APP`, `WEB_APP`, `SQL_SERVER`.
- Secret: `DB_CONNECTION` (connectionstring voor de migraties).
- Repository-variabele `ENABLE_AZURE_DEPLOYMENT=true`.
- Het subject van de federated credential gebruikt het nieuwe formaat met vaste ID's: `repo:ThijsDronkers@<id>/WebApplication1@<id>:environment:azure`. Opvragen kan met `gh api repos/ThijsDronkers/WebApplication1/actions/oidc/customization/sub`.

### Problemen die ik tegenkwam

- `global.json` zet de .NET SDK vast op 10. De GitHub-runner had standaard SDK 11, en daarmee faalde de migratiebundle.
- Vóór `dotnet ef migrations bundle --target-runtime linux-x64` is `dotnet restore -r linux-x64` nodig.

**Tweede publicatie:** pas een zichtbare tekst aan (bijvoorbeeld de footer in `frontend/src/App.jsx`: `versie 1` → `versie 2`), commit en push. Na de run staat de nieuwe tekst online, en projecten en blogposts die eerder zijn aangemaakt staan er nog (de database wordt niet opnieuw gemaakt, alleen nieuwe migraties worden uitgevoerd).

## Bewijs

### `dotnet test`

```text
Passed!  - Failed:     0, Passed:    47, Skipped:     0, Total:    47, Duration: 15 s - WebApplication1.Tests.dll (net10.0)
```

### `npm run build` (in `frontend/`)

```text
vite v7.3.7 building client environment for production...
transforming...
✓ 61 modules transformed.
rendering chunks...
computing gzip size...
dist/index.html                   0.41 kB │ gzip:  0.27 kB
dist/assets/index-BKcpYNUc.css    2.66 kB │ gzip:  0.99 kB
dist/assets/index-BcOtPMmb.js   250.46 kB │ gzip: 78.75 kB
✓ built in 1.46s
```

### Handmatige controle via de proxy (zonder echte wachtwoorden of cookiewaarden)

| Controle | Resultaat |
|---|---|
| `POST /api/auth/register` zonder `X-CSRF-TOKEN` | `400` |
| Registreren met CSRF-token | `200`, rol `Gast` |
| `GET /api/auth/me` vóór/na inloggen | `401` / `{"email":"…","roles":["Gast"]}` |
| `Set-Cookie` na inloggen | `Portfolio.Session=…; path=/; samesite=lax; httponly` |
| `POST /api/projects` als Gast / anoniem | `403` / `401` |
| `POST /api/projects` als Editor met lege titel | `400` met fouten per veld |
| `/projects/1` direct openen via nginx | `200` (React Router neemt het over) |
| `docker compose down` + `up` | Project nog aanwezig (named volume) |

### Live controle (Azure)

Workflow-run: `verify` ✔, `publish` ✔, `deploy` ✔.

| Controle | Resultaat |
|---|---|
| `http://…` openen | `301` → `https://…` |
| `GET /api/projects` | `200` (lege lijst na de eerste migratie) |
| Registreren zonder `X-CSRF-TOKEN` | `400` |
| Registreren + inloggen met token | `200` |
| `Set-Cookie` na inloggen | `Portfolio.Session=…; path=/; secure; samesite=lax; httponly` |
| `GET /api/auth/me` | `{"email":"…","roles":["Gast"]}` |
| `POST /api/projects` als Gast | `403` |
| `/projects/1` direct openen | `200` (nginx geeft `index.html`) |

### Tweede publicatie

Zichtbare wijziging: de styling van mijn portfolio uit opdracht 2 overgenomen, en de footer van `versie 1` naar `versie 2`. De workflow-run gaf `verify` ✔, `publish` ✔ en `deploy` ✔.

| | Vóór de deploy | Na de deploy |
|---|---|---|
| Footer | `versie 1` | `versie 2` |
| `GET /api/projects` | "Eerste project" | "Eerste project" |
| `GET /api/blogposts` | "Eerste blogpost" | "Eerste blogpost" |

De data blijft bewaard, omdat de database niet opnieuw wordt gemaakt. De workflow voert alleen nieuwe migraties uit.

## AI-gebruik

<!-- Vul dit zelf eerlijk aan per onderdeel, zoals de rubric vraagt. -->
Bij opdracht 5 en 6 heb ik Claude Code (Anthropic) gebruikt als hulp bij: het opzetten van de React-structuur op basis van MovieLab les 9–12, de CSRF-/cookie-configuratie, de Dockerfiles, `compose.yaml` en de GitHub Actions-workflow. Ik heb alle code doorgelopen, lokaal getest (zie Bewijs) en kan elk onderdeel uitleggen.
