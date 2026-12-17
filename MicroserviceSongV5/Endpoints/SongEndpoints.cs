using MicroserviceSongV5.Data;
using MicroserviceSongV5.Models;
using Microsoft.EntityFrameworkCore;

namespace MicroserviceSongV5.Endpoints;

// Endpoints CRUD para gestionar las canciones de la tabla TBL_SONG.
public static class SongEndpoints
{
    public static RouteGroupBuilder MapSongEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/songs")
            .WithTags("Songs");

        group.MapGet("/", GetAllSongs)
            .WithName("GetSongs")
            .WithSummary("Lista todas las canciones")
            .WithDescription("Devuelve todas las canciones registradas en TBL_SONG ordenadas por ID.")
            .Produces<List<Song>>(StatusCodes.Status200OK);

        group.MapGet("/{id:int}", GetSongById)
            .WithName("GetSongById")
            .WithSummary("Obtiene una canción por su ID")
            .Produces<Song>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status404NotFound);

        group.MapPost("/", CreateSong)
            .WithName("CreateSong")
            .WithSummary("Registra una nueva canción")
            .Accepts<SongRequest>("application/json")
            .Produces<Song>(StatusCodes.Status201Created)
            .ProducesValidationProblem(StatusCodes.Status400BadRequest);

        group.MapPut("/{id:int}", UpdateSong)
            .WithName("UpdateSong")
            .WithSummary("Actualiza una canción existente")
            .Accepts<SongRequest>("application/json")
            .Produces<Song>(StatusCodes.Status200OK)
            .ProducesValidationProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound);

        group.MapDelete("/{id:int}", DeleteSong)
            .WithName("DeleteSong")
            .WithSummary("Elimina una canción por su ID")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesProblem(StatusCodes.Status404NotFound);

        return group;
    }

    // GET /api/songs
    private static async Task<IResult> GetAllSongs(SongDbContext db)
    {
        var songs = await db.Songs
            .AsNoTracking()
            .OrderBy(s => s.Id)
            .ToListAsync();

        return Results.Ok(songs);
    }

    // GET /api/songs/{id}
    private static async Task<IResult> GetSongById(int id, SongDbContext db)
    {
        var song = await db.Songs
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id);

        return song is null ? NotFound(id) : Results.Ok(song);
    }

    // POST /api/songs
    private static async Task<IResult> CreateSong(SongRequest? request, SongDbContext db)
    {
        if (request is null)
        {
            return InvalidBody();
        }

        var errors = request.Validate();
        if (errors.Count > 0)
        {
            return Results.ValidationProblem(errors, title: "Datos de la canción inválidos.");
        }

        var song = new Song
        {
            Name = request.Name.Trim(),
            Path = request.Path.Trim(),
            Plays = request.Plays
        };

        db.Songs.Add(song);
        await db.SaveChangesAsync();

        return Results.Created($"/api/songs/{song.Id}", song);
    }

    // PUT /api/songs/{id}
    private static async Task<IResult> UpdateSong(int id, SongRequest? request, SongDbContext db)
    {
        if (request is null)
        {
            return InvalidBody();
        }

        var errors = request.Validate();
        if (errors.Count > 0)
        {
            return Results.ValidationProblem(errors, title: "Datos de la canción inválidos.");
        }

        var song = await db.Songs.FirstOrDefaultAsync(s => s.Id == id);
        if (song is null)
        {
            return NotFound(id);
        }

        song.Name = request.Name.Trim();
        song.Path = request.Path.Trim();
        song.Plays = request.Plays;

        await db.SaveChangesAsync();

        return Results.Ok(song);
    }

    // DELETE /api/songs/{id}
    private static async Task<IResult> DeleteSong(int id, SongDbContext db)
    {
        var song = await db.Songs.FirstOrDefaultAsync(s => s.Id == id);
        if (song is null)
        {
            return NotFound(id);
        }

        db.Songs.Remove(song);
        await db.SaveChangesAsync();

        return Results.NoContent();
    }

    // Respuesta 404 uniforme cuando la canción no existe.
    private static IResult NotFound(int id) =>
        Results.Problem(
            statusCode: StatusCodes.Status404NotFound,
            title: "Canción no encontrada.",
            detail: $"No existe una canción con el ID {id}.");

    // Respuesta 400 cuando el cuerpo de la solicitud está vacío o es inválido.
    private static IResult InvalidBody() =>
        Results.Problem(
            statusCode: StatusCodes.Status400BadRequest,
            title: "Solicitud inválida.",
            detail: "El cuerpo de la solicitud es obligatorio y debe ser un objeto JSON válido.");
}
