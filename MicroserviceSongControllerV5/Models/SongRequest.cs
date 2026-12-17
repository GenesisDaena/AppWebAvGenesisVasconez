using System.ComponentModel.DataAnnotations;

namespace MicroserviceSongControllerV5.Models;

// Datos que el cliente envía para registrar o actualizar una canción.
public class SongRequest
{
    /// <summary>Nombre de la canción (máximo 50 caracteres).</summary>
    [Required(ErrorMessage = "El nombre de la canción es obligatorio.")]
    [StringLength(50, ErrorMessage = "El nombre de la canción no puede superar los 50 caracteres.")]
    public string Name { get; set; } = string.Empty;

    /// <summary>Ruta del archivo de audio (máximo 255 caracteres).</summary>
    [Required(ErrorMessage = "La ruta de la canción es obligatoria.")]
    [StringLength(255, ErrorMessage = "La ruta de la canción no puede superar los 255 caracteres.")]
    public string Path { get; set; } = string.Empty;

    /// <summary>Cantidad de reproducciones (entero mayor o igual a 0).</summary>
    [Range(0, int.MaxValue, ErrorMessage = "Las reproducciones deben ser un número entero mayor o igual a 0.")]
    public int? Plays { get; set; }
}
