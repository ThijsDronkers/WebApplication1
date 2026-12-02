# Portfolio API

Backend voor mijn portfoliosite. De API ondersteunt volledige CRUD (aanmaken, opvragen, wijzigen en verwijderen) voor **projecten** en **blogposts**. Gegevens worden via Entity Framework Core opgeslagen in SQL Server.

## Technieken

- .NET 10
- ASP.NET Core Web API (controllers)
- ASP.NET Core Identity met rollen `Gast`, `Editor` en `Admin`
- Entity Framework Core 10 met SQL Server (LocalDB)
- Swagger UI via Swashbuckle.AspNetCore

## Vereisten

- .NET 10 SDK
- SQL Server LocalDB (wordt meegeleverd met de Visual Studio-workload *ASP.NET and web development*)
- EF Core CLI:

```bash
dotnet tool install --global dotnet-ef
```

Als `dotneo `al geïnstalleerd is:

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
dotnet user-secrets set "Seed:EditorPassword" "Editor123!Aa" --project WebApplication1
dotnet user-secrets set "Seed:AdminEmail" "admin@localhost.test" --project WebApplication1
dotnet user-secrets set "Seed:AdminPassword" "Admin123!Aa" --project WebApplication1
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
  "password": "Gebruiker123!Aa"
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
  "password": "Editor123!Aa"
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
