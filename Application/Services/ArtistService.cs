using Application.DTO;
using Application.Interfaces;
using Application.Models;

namespace Application.Services
{
    public class ArtistService
    {
        private readonly IArtistRepository _artistRepository;

        public ArtistService(IArtistRepository artistRepository)
        {
            _artistRepository = artistRepository;
        }

        public List<Artist> GetAll()
        {
            return _artistRepository.GetAll();
        }

        public async Task<Artist?> GetByIdAsync(int id)
        {
            return await _artistRepository.GetByIdAsync(id);
        }

        public async Task<int> AddAsync(CreateArtistDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
            {
                throw new ArgumentException("Artist name cannot be empty.");
            }

            if (string.IsNullOrWhiteSpace(dto.Description))
            {
                throw new ArgumentException("Description cannot be empty.");
            }

            //Artist artist = new Artist
            //{
            //    Name = dto.Name,
            //    Description = dto.Description
            //};

            return await _artistRepository.AddArtistAsync(dto);
        }

        public async Task<int> UpdateAsync(Artist artist)
        {
            return await _artistRepository.UpdateArtistAsync(artist);
        }

        public async Task<int> DeleteAsync(int id)
        {
            return await _artistRepository.DeleteArtistAsync(id);
        }
    }
}
