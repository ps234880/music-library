using Persistence.Models;

namespace Persistence.Interfaces
{
    public interface ISongRepository
    {
        List<Song> GetAll();

        Task<Song?> GetByIdAsync(int id);

        Task<int> UpdateSongAsync(Song song);

        Task<int> AddSongAsync(Song song);

        Task<int> DeleteSongAsync(int id);
    }
}
