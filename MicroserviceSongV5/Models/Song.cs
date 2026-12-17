namespace MicroserviceSongV5.Models;

// Entidad que representa una canción almacenada en la tabla TBL_SONG.
public class Song
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Path { get; set; } = string.Empty;

    public int? Plays { get; set; }
}
