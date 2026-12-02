using System.ComponentModel.DataAnnotations;

namespace Persistence.Models
{
    public class Song
    {
        public int Id { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Select an artist.")]
        public int ArtistId { get; set; }

        //[Required(ErrorMessage = "Select an artist.")]
        public string? ArtistName { get; set; }

        //[Required(ErrorMessage = "Title is required.")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Genre is required.")]
        public string Genre { get; set; } = string.Empty;

        [Required(ErrorMessage = "Duration is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1.")]
        public int DurationInSeconds { get; set; }

        [Required(ErrorMessage = "Image is required.")]
        public string Image { get; set; } = string.Empty;

        [Required(ErrorMessage = "File is required.")]
        public string File { get; set; } = string.Empty;
    }
}
