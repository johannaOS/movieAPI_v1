using System.ComponentModel.DataAnnotations;

namespace Movie.Core.DTOs
{
    public class MovieUpdateDto
    {
        [Required]
        [StringLength(200)]
        public string Title { get; set; } = "";

        [Range(1888, 2100)]
        public int Year { get; set; }

        [Range(1, int.MaxValue)]
        public int GenreId { get; set; }

        [Range(1, 600)]
        public int Duration { get; set; }
    }
}