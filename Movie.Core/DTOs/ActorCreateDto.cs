using System.ComponentModel.DataAnnotations;
using Movie.Core.Validation;

namespace Movie.Core.DTOs
{
    public class ActorCreateDto
    {
        [Required]
        [StringLength(50)]
        public string Name { get; set; } = "";
        [Required]
        [YearRange(1930)]
        public int BirthYear { get; set; }
    }
}
