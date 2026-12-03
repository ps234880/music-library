using Application.Interfaces;
using Application.Models;

namespace Application.Test
{
    public class MockArtistRepository : IArtistRepository
    {

        private List<Artist> artists = new List<Artist>
        {
            new Artist { Id = 1, Name = "Artist One", Description = "Description"},
            new Artist { Id = 2, Name = "Artist Two", Description = "Description"}
        };

        public List<Artist> GetAll()
        {
            return artists;
        }

        public Task<int> AddArtistAsync(Artist artist)
        {
            return Task.FromResult(1);
        }


        public Task<Artist?> GetByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<int> UpdateArtistAsync(Artist artist)
        {
            throw new NotImplementedException();
        }

        public Task<int> DeleteArtistAsync(int id)
        {
            throw new NotImplementedException();
        }
    }
}
