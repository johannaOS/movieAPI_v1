using System.ComponentModel.DataAnnotations;

namespace Movie.Core.DTOs
{
    public class MovieDetailsDto
    {
        [StringLength(1000)]
        public string Synopsis { get; set; } = "";
        [StringLength(50)]
        public string Language { get; set; } = "";
        public decimal Budget { get; set; }
    }
}