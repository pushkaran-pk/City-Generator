using CityGenerator.Osm;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<IOsmParser, OsmParser>();

var app = builder.Build();

app.MapPost("/api/maps/statistics", async (IFormFile file, IOsmParser parser, CancellationToken cancellationToken) =>
{
    try
    {
        await using var stream = file.OpenReadStream();
        var map = await parser.ParseAsync(stream, cancellationToken);
        return Results.Ok(map.GetStatistics());
    }
    catch (OsmFormatException exception)
    {
        return Results.Problem(exception.Message, statusCode: StatusCodes.Status400BadRequest);
    }
})
// No cookies or sign-in, so there is no session for a forged request to abuse.
.DisableAntiforgery();

app.Run();

public partial class Program;
