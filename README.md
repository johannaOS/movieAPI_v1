# MovieAPI

Ett Web API för filmer, byggt med ASP.NET Core och EF Core i en arkitektur med flera lager.

## Endpoints

Alla routes börjar med `api/Movies`.

- **`GET api/Movies?page=1&pageSize=10`** hämtar filmer, en sida i taget. Svarar 200.
- **`GET api/Movies/{id}`** hämtar en film. Svarar 200, eller 404 om filmen inte finns.
- **`POST api/Movies`** skapar en film. Svarar 201 med en `Location`-header som pekar på den nya filmen, eller 400 vid ogiltig indata eller bruten affärsregel.
- **`PUT api/Movies/{id}`** ersätter en films uppgifter. Svarar 204, 400 eller 404.
- **`PATCH api/Movies/{id}`** uppdaterar delar av en film och dess detaljer. Svarar 204, 400 eller 404.
- **`DELETE api/Movies/{id}`** tar bort en film. Svarar 204, eller 404 om filmen inte finns.
- **`POST api/Movies/{movieId}/actors`** skapar en skådespelare och kopplar henne till filmen. Svarar 200, 400 eller 404.
- **`POST api/Movies/{movieId}/reviews`** lägger till en recension på filmen. Svarar 200, 400 eller 404.

### Paging

`GET api/Movies` tar emot två frågeparametrar:

- `page`: vilken sida som ska hämtas. Standard är 1. Värden under 1 blir 1.
- `pageSize`: antal filmer per sida. Standard är 10, och högsta tillåtna är 100. Ett större värde blir 100.

Metadata om sidindelningen skickas i headern `X-Pagination`:

```json
{ "TotalItems": 27, "CurrentPage": 1, "TotalPages": 3, "PageSize": 10 }
```

### Request bodies

**POST och PUT `api/Movies`**

```json
{ "title": "Stjärnnatten", "year": 2019, "genreId": 2, "duration": 120 }
```

**PATCH `api/Movies/{id}`**

PATCH använder JSON Patch. Headern `Content-Type` måste vara `application/json-patch+json`.

```json
[
  { "op": "replace", "path": "/title", "value": "Ny titel" },
  { "op": "replace", "path": "/details/budget", "value": 500000 }
]
```

Möjliga sökvägar: `/title`, `/year`, `/genreId`, `/duration`, `/details/synopsis`, `/details/language` och `/details/budget`. Om filmen saknar detaljer skapas de vid patchen.

**POST `api/Movies/{movieId}/actors`**

```json
{ "name": "Anna Lind", "birthYear": 1985 }
```

**POST `api/Movies/{movieId}/reviews`**

```json
{ "reviewerName": "Jonas", "comment": "Riktigt spännande!", "rating": 5 }
```

## Validering

Indata kontrolleras innan något når servicelagret. Fel ger 400 med en lista över de fält som är ogiltiga.

- **Film:** Titeln är obligatorisk och får vara högst 200 tecken. Året måste ligga mellan 1888 och 2100, och längden mellan 1 och 600 minuter. Ett `genreId` måste anges.
- **Recension:** Recensentens namn är obligatoriskt och får vara högst 50 tecken. Kommentaren är obligatorisk och får vara högst 1000 tecken. Betyget måste vara mellan 1 och 5.
- **Skådespelare:** Namnet är obligatoriskt och får vara högst 50 tecken. Födelseåret måste ligga mellan 1930 och innevarande år.

## Affärsregler

Affärsreglerna kontrolleras i servicelagret. När en regel bryts svarar API:t 400.

1. **Max 10 recensioner per film.** Den elfte recensionen avvisas.
2. **En skådespelare kopplas inte två gånger till samma film.** Varje anrop till `actors` skapar en ny skådespelare, så samma skådespelare kan inte kopplas till en film en andra gång.
3. **Budgeten får inte vara negativ.**
4. **En dokumentär får inte ha fler än 10 skådespelare.** Den elfte skådespelaren avvisas.
5. **En dokumentär får inte ha en budget över 1 000 000.** Regeln kontrolleras både när budgeten ändras och när genren ändras till dokumentär.
6. **Två filmer får inte ha samma titel.** Regeln kontrolleras vid POST, PUT och PATCH.
7. **Genren måste finnas.** En film kan bara kopplas till en befintlig genre.

## Felhantering

Fel hanteras centralt av en middleware i API-projektet. Servicelagret kastar undantag, och middlewaren gör om dem till ett svar i formatet ProblemDetails:

```json
{
  "status": 400,
  "title": "Titeln finns redan",
  "detail": "Det finns redan en film med titeln 'Stjärnnatten'.",
  "instance": "/api/Movies"
}
```

Ogiltig indata och brutna affärsregler ger 400. Om filmen i URL:en inte finns blir svaret 404. Oväntade fel ger 500, och då visas inga interna detaljer i svaret.
