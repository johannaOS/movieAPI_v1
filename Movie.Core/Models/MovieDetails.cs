using Movie.Core.Exceptions;
using System.ComponentModel.DataAnnotations.Schema;

namespace Movie.Core.Models
{
    public class MovieDetails
    {
        private decimal _budget;

        public int Id { get; set; }
        public string Synopsis { get; set; } = "";
        public string Language { get; set; } = "";
        public decimal Budget
        {
            get => _budget;
            set => _budget = value < 0
                ? throw new BusinessRuleException("Budget får inte vara negativ.")
                : value;
        }
        public int MovieId { get; set; }
        public Movies? Movie { get; set; } = null!;
    }
}
