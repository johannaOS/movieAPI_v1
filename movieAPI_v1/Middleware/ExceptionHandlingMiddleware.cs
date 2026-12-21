using System.Text.Json; //Används för att omvandla C# objekt till Json som är det API:t svarar med.
using Microsoft.AspNetCore.Mvc; // Här finns klassen ProblemDetails, standardformat för felsvar i ett API.
using Movie.Core.Exceptions;

namespace MovieAPI.Middleware
{
    // - next:   resten av pipelinen. Typen RequestDelegate betyder "en funktion som
    //           tar emot ett HTTP-anrop och hanterar det". Att anropa next betyder
    //           att skicka anropet vidare till nästa steg, och i slutänden till controllern.
    // - logger: ett verktyg för att skriva meddelanden till loggen, så att utvecklare
    //           kan se vad som gått fel. <ExceptionHandlingMiddleware> anger vilken
    //           klass loggmeddelandena kommer ifrån.
    public class ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        // ASP.NET Core letar efter en metod som heter exakt InvokeAsync och anropar den
        // en gång för varje HTTP-anrop.
        //
        // - HttpContext context: allt om det aktuella anropet, både förfrågan
        //           (URL, body, headers) och svaret som ska skickas tillbaka.
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                // Skicka anropet vidare genom resten av pipelinen.
                // Controllern, servicen och repositoryt körs alla inuti det här anropet.
                await next(context);
            }
            catch (Exception ex)
            {
                // Lämna över till hjälpmetoden nedan, som bygger felsvaret.
                await HandleExceptionAsync(context, ex);
            }
        }

        // En hjälpmetod som gör om ett undantag till ett HTTP-svar.
        private async Task HandleExceptionAsync(HttpContext context, Exception ex)
        {
            // Här väljs statuskod och rubrik utifrån vilken typ av undantag det är.
            //
            // "ex switch { ... }" är ett switch-uttryck: det jämför ex mot raderna
            // uppifrån och ner och använder den första som passar.
            //
            // Resultatet är ett par med två värden, (statuskod, rubrik), som kallas en tuple.
            // "var (statusCode, title) =" packar upp paret till två variabler på en gång.
            //
            // Ordningen är viktig. De specifika undantagen ärver från BusinessRuleException,
            // alltså är de också BusinessRuleException. Om basklassen stod först skulle
            // den matcha alla, och de specifika rubrikerna skulle aldrig användas.
            var (statusCode, title) = ex switch
            {
                // 400 Bad Request: klienten skickade något som bryter mot reglerna.
                GenreNotFoundException => (StatusCodes.Status400BadRequest, "Ogiltig genre"),
                TitleAlreadyExistsException => (StatusCodes.Status400BadRequest, "Titeln finns redan"),
                BudgetLimitExceededException => (StatusCodes.Status400BadRequest, "Ogiltig budget"),
                ActorLimitExceededException => (StatusCodes.Status400BadRequest, "Ogiltigt antal skådespelare"),
                ReviewLimitExceededException => (StatusCodes.Status400BadRequest, "Gräns för reviews nådd"),

                // Övriga affärsregler som saknar en egen rad ovan, till exempel negativ budget.
                BusinessRuleException => (StatusCodes.Status400BadRequest, "Affärsregel bruten"),

                NotFoundException => (StatusCodes.Status404NotFound, "Hittades inte"),

                // "_" betyder "allt annat". Det är fel vi inte räknat med, alltså buggar
                // eller att databasen inte svarar. 
                _ => (StatusCodes.Status500InternalServerError, "Ett oväntat fel inträffade")
            };

            // Bara oväntade fel loggas. Brutna affärsregler är förväntade och inget fel i koden.
            if (statusCode == StatusCodes.Status500InternalServerError)
            logger.LogError(ex, "Ohanterat undantag för {Path}", context.Request.Path);

            // Bygg felsvaret i standardformatet ProblemDetails.
            var problem = new ProblemDetails
            {
                Status = statusCode,
                Title = title,
                // Visa aldrig interna felmeddelanden för oväntade fel.
                Detail = statusCode == StatusCodes.Status500InternalServerError ? null : ex.Message,
                // Vilken adress anropet gick till, så att klienten ser vilket anrop som misslyckades.
                Instance = context.Request.Path
            };

            // Sätt statuskoden på HTTP-svaret.
            context.Response.StatusCode = statusCode;

            // Gör om problem-objektet till JSON och skriv det som svarets innehåll.
            // - Andra argumentet, null, betyder "använd standardinställningarna för JSON".
            //   "(JsonSerializerOptions?)" talar om för kompilatorn vilken sorts null det är,
            //   eftersom metoden finns i flera varianter som annars inte går att skilja åt.
            // - Tredje argumentet är svarets Content-Type, alltså vilket format innehållet har.
            //   "application/problem+json" är den officiella typen för ProblemDetails.
            await context.Response.WriteAsJsonAsync(problem, (JsonSerializerOptions?)null, "application/problem+json");
        }
    }
}