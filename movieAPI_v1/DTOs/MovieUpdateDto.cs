using System.ComponentModel.DataAnnotations;

namespace movieAPI_v1.DTOs
{
    public class MovieUpdateDto
    {
        [Required]
        [StringLength(200)]
        public string Title { get; set; } = "";

        [Range(1888, 2100)]
        public int Year { get; set; }

        [Required]
        [StringLength(50)]
        public string Genre { get; set; } = "";

        [Range(1, 600)]
        public int Duration { get; set; }
    }
}