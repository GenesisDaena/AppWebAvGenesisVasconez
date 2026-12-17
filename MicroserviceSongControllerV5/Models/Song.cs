namespace MicroserviceSongControllerV5.Models;

// Entidad que representa una canción de la tabla TBL_SONG.
public class Song
{
    /// <summary>Identificador único de la canción (ID_SONG).</summary>
    public int Id { get; set; }

    /// <summary>Nombre de la canción (SONG_NAME).</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Ruta del archivo de audio (SONG_PATH).</summary>
    public string Path { get; set; } = string.Empty;

    /// <summary>Cantidad de reproducciones (PLAYS).</summary>
    public int? Plays { get; set; }
}
