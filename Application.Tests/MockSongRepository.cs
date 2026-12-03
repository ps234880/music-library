using Persistence.Interfaces;
using Persistence.Models;

namespace Application.Test
{
    public class MockSongRepository : ISongRepository
    {
        private readonly List<Song> _songs = new List<Song>() 
        {
            new Song
            {
                Id = 1,
                ArtistId = 1,
                Title = "Song One",
                Genre = "Pop",
                DurationInSeconds = 180,
                Image = "image1.jpg",
                File = "song1.mp3"
            },
            new Song
            {
                Id = 2,
                ArtistId = 2,
                Title = "Song Two",
                Genre = "Rock",
                DurationInSeconds = 200,
                Image = "image2.jpg",
                File = "song2.mp3"
            }
        };

        public List<Song> GetAll()
        {
            return _songs;
        }

        public Task<Song?> GetByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<int> AddSongAsync(Song song)
        {
            throw new NotImplementedException();
        }

        public Task<int> UpdateSongAsync(Song song)
        {
            throw new NotImplementedException();
        }

        public Task<int> DeleteSongAsync(int id)
        {
            return Task.FromResult(1);
        }
    }
}