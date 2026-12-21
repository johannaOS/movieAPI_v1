using System.ComponentModel.DataAnnotations;

namespace Movie.Core.DTOs
{
    public class ReviewCreateDto
    {
        [Required]
        [StringLength(50)]
        public string ReviewerName { get; set; } = "";
        [Required]
        [StringLength(1000)]
        public string Comment { get; set; } = "";
        [Required]
        [Range(1,5)]
        public int Rating { get; set; }
    }
}