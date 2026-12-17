using MicroserviceSongControllerV5.Models;

namespace MicroserviceSongControllerV5.Interfaces;

// Contrato de las operaciones CRUD sobre las canciones.
public interface ISongService
{
    Task<IReadOnlyList<Song>> GetAllAsync();

    Task<Song?> GetByIdAsync(int id);

    Task<Song> CreateAsync(SongRequest request);

    Task<Song?> UpdateAsync(int id, SongRequest request);

    Task<bool> DeleteAsync(int id);
}
