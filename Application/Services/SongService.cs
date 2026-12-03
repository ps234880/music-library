using Application.DTO;
using Application.Interfaces;
using Application.Models;

namespace Application.Services
{
    public class SongService
    {
        private readonly ISongRepository _songRepository;
        private readonly IArtistRepository _artistRepository;

        public SongService(ISongRepository songRepository, IArtistRepository artistRepository)
        {
            _songRepository = songRepository;
            _artistRepository = artistRepository;

        }

        public List<SongWithArtistDto> GetAll()
        {
            List<Song> songs = _songRepository.GetAll();
            List<Artist> artists = _artistRepository.GetAll();

            List<SongWithArtistDto> items = new List<SongWithArtistDto>();

            foreach (Song song in songs)
            {
                string artistName = string.Empty;

                foreach (Artist artist in artists)
                {
                    if (artist.Id == song.ArtistId)
                    {
                        artistName = artist.Name;
                        break;
                    }
                }

                items.Add(new SongWithArtistDto
                {
                    Id = song.Id,
                    ArtistName = artistName,
                    Title = song.Title,
                    Genre = song.Genre,
                    DurationInSeconds = song.DurationInSeconds,
                    Image = song.Image,
                    File = song.File
                });
            }

            return items;
        }

        public async Task<Song?> GetByIdAsync(int id)
        {
            return await _songRepository.GetByIdAsync(id);
        }

        public async Task<int> AddAsync(Song song)
        {
            if (string.IsNullOrWhiteSpace(song.Title))
            {
                throw new ArgumentException("Een nummer heeft een titel nodig.");
            }

            if (song.ArtistId <= 0)
            {
                throw new ArgumentException("Select an artist.", nameof(song.ArtistId));
            }

            if (string.IsNullOrWhiteSpace(song.Genre))
            {
                throw new ArgumentException("Een nummer heeft een genre nodig.");
            }

            if (song.DurationInSeconds <= 0)
            {
                throw new ArgumentException("De duur moet groter dan nul zijn.");
            }

            if (string.IsNullOrWhiteSpace(song.Image))
            {
                throw new ArgumentException("Een nummer heeft een foto nodig.");
            }

            if (string.IsNullOrWhiteSpace(song.File))
            {
                throw new ArgumentException("Een nummer heeft een bestand nodig.");
            }

            return await _songRepository.AddSongAsync(song);
        }

        public async Task<int> UpdateAsync(Song song)
        {
            return await _songRepository.UpdateSongAsync(song);
        }

        public async Task<int> DeleteAsync(int id)
        {
            return await _songRepository.DeleteSongAsync(id);
        }
    }
}
