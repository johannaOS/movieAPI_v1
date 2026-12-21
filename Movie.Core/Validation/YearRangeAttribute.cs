using System.ComponentModel.DataAnnotations;

namespace Movie.Core.Validation
{
    public class YearRangeAttribute : ValidationAttribute
    {
        private readonly int minYear;

        public YearRangeAttribute(int minYear)
        {
            this.minYear = minYear;
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is not int year)
                return new ValidationResult($"{validationContext.DisplayName} måste vara ett heltal.");

            int maxYear = DateTime.Today.Year;

            if (year < minYear || year > maxYear)
                return new ValidationResult(
                    $"{validationContext.DisplayName} måste vara mellan {minYear} och {maxYear}.");

            return ValidationResult.Success;
        }
    }
}