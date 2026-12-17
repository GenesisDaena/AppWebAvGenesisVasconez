using MicroserviceSongControllerV5.Data;
using MicroserviceSongControllerV5.Interfaces;
using MicroserviceSongControllerV5.Models;
using Microsoft.EntityFrameworkCore;

namespace MicroserviceSongControllerV5.Services;

// Implementación del servicio de canciones usando Entity Framework Core.
public class SongService : ISongService
{
    private readonly SongDbContext _context;

    public SongService(SongDbContext context)
    {
        _context = context;
    }

    // Devuelve todas las canciones ordenadas por ID sin rastreo de cambios.
    public async Task<IReadOnlyList<Song>> GetAllAsync()
    {
        return await _context.Songs
            .AsNoTracking()
            .OrderBy(s => s.Id)
            .ToListAsync();
    }

    // Busca una canción por su ID; devuelve null si no existe.
    public async Task<Song?> GetByIdAsync(int id)
    {
        return await _context.Songs
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id);
    }

    // Registra una nueva canción y devuelve la entidad con el ID generado.
    public async Task<Song> CreateAsync(SongRequest request)
    {
        var song = new Song
        {
            Name = request.Name.Trim(),
            Path = request.Path.Trim(),
            Plays = request.Plays
        };

        _context.Songs.Add(song);
        await _context.SaveChangesAsync();

        return song;
    }

    // Actualiza una canción existente; devuelve null si el ID no existe.
    public async Task<Song?> UpdateAsync(int id, SongRequest request)
    {
        var song = await _context.Songs.FirstOrDefaultAsync(s => s.Id == id);
        if (song is null)
        {
            return null;
        }

        song.Name = request.Name.Trim();
        song.Path = request.Path.Trim();
        song.Plays = request.Plays;

        await _context.SaveChangesAsync();

        return song;
    }

    // Elimina una canción por su ID; devuelve false si no existe.
    public async Task<bool> DeleteAsync(int id)
    {
        var song = await _context.Songs.FirstOrDefaultAsync(s => s.Id == id);
        if (song is null)
        {
            return false;
        }

        _context.Songs.Remove(song);
        await _context.SaveChangesAsync();

        return true;
    }
}
