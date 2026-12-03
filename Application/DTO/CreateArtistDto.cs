using System.ComponentModel.DataAnnotations;

namespace Application.DTO
{
    public class CreateArtistDto
    {
        [Required(ErrorMessage = "Artist name is required.")]
        public string? Name { get; set; }

        [Required(ErrorMessage = "Description is required.")]
        public string? Description { get; set; }
    }
}
