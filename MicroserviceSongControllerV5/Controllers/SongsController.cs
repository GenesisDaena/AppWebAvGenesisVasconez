using MicroserviceSongControllerV5.Interfaces;
using MicroserviceSongControllerV5.Models;
using Microsoft.AspNetCore.Mvc;

namespace MicroserviceSongControllerV5.Controllers;

// Controlador REST para las operaciones CRUD de canciones.
[ApiController]
[Route("api/songs")]
[Produces("application/json")]
[Tags("Songs")]
public class SongsController : ControllerBase
{
    private readonly ISongService _songService;

    // Inyección de dependencias del servicio de canciones.
    public SongsController(ISongService songService)
    {
        _songService = songService;
    }

    /// <summary>Lista todas las canciones registradas.</summary>
    /// <remarks>Devuelve las canciones de TBL_SONG ordenadas por ID.</remarks>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<Song>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<Song>>> GetAll()
    {
        var songs = await _songService.GetAllAsync();
        return Ok(songs);
    }

    /// <summary>Obtiene una canción por su ID.</summary>
    /// <param name="id">Identificador de la canción.</param>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(Song), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Song>> GetById(int id)
    {
        var song = await _songService.GetByIdAsync(id);
        return song is null ? SongNotFound(id) : Ok(song);
    }

    /// <summary>Registra una nueva canción.</summary>
    /// <param name="request">Datos de la canción a registrar.</param>
    [HttpPost]
    [Consumes("application/json")]
    [ProducesResponseType(typeof(Song), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Song>> Create([FromBody] SongRequest? request)
    {
        if (request is null)
        {
            return InvalidBody();
        }

        var song = await _songService.CreateAsync(request);

        // 201 Created con la ubicación del recurso recién creado.
        return CreatedAtAction(nameof(GetById), new { id = song.Id }, song);
    }

    /// <summary>Actualiza una canción existente.</summary>
    /// <param name="id">Identificador de la canción a actualizar.</param>
    /// <param name="request">Nuevos datos de la canción.</param>
    [HttpPut("{id:int}")]
    [Consumes("application/json")]
    [ProducesResponseType(typeof(Song), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Song>> Update(int id, [FromBody] SongRequest? request)
    {
        if (request is null)
        {
            return InvalidBody();
        }

        var song = await _songService.UpdateAsync(id, request);
        return song is null ? SongNotFound(id) : Ok(song);
    }

    /// <summary>Elimina una canción por su ID.</summary>
    /// <param name="id">Identificador de la canción a eliminar.</param>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _songService.DeleteAsync(id);
        return deleted ? NoContent() : SongNotFound(id);
    }

    // Respuesta 404 uniforme cuando la canción no existe.
    private ActionResult SongNotFound(int id) =>
        Problem(
            statusCode: StatusCodes.Status404NotFound,
            title: "Canción no encontrada.",
            detail: $"No existe una canción con el ID {id}.");

    // Respuesta 400 cuando el cuerpo de la solicitud está vacío o no es válido.
    private ActionResult InvalidBody() =>
        Problem(
            statusCode: StatusCodes.Status400BadRequest,
            title: "Solicitud inválida.",
            detail: "El cuerpo de la solicitud es obligatorio y debe ser un objeto JSON válido.");
}
