using System.ComponentModel.DataAnnotations;
using System.Text.Json;

namespace MicroserviceSongV5.Models;

// Datos que el cliente envía para registrar o actualizar una canción.
public sealed class SongRequest
{
    [Required(ErrorMessage = "El nombre de la canción es obligatorio.")]
    [StringLength(50, ErrorMessage = "El nombre de la canción no puede superar los 50 caracteres.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "La ruta de la canción es obligatoria.")]
    [StringLength(255, ErrorMessage = "La ruta de la canción no puede superar los 255 caracteres.")]
    public string Path { get; set; } = string.Empty;

    [Range(0, int.MaxValue, ErrorMessage = "Las reproducciones deben ser un número entero mayor o igual a 0.")]
    public int? Plays { get; set; }

    // Ejecuta las validaciones y devuelve los errores con los nombres en camelCase (como en JSON).
    public Dictionary<string, string[]> Validate()
    {
        var results = new List<ValidationResult>();
        var context = new ValidationContext(this);
        var errors = new Dictionary<string, string[]>();

        if (Validator.TryValidateObject(this, context, results, validateAllProperties: true))
        {
            return errors;
        }

        foreach (var group in results.GroupBy(r => r.MemberNames.FirstOrDefault() ?? string.Empty))
        {
            var field = JsonNamingPolicy.CamelCase.ConvertName(group.Key);
            errors[field] = group.Select(r => r.ErrorMessage ?? "Valor inválido.").ToArray();
        }

        return errors;
    }
}
