using System.ComponentModel.DataAnnotations;

namespace MvcMovie.Models;

public class NotInFutureAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext context)
    {
        if (value is DateTime date && date.Date > DateTime.Today)
        {
            return new ValidationResult("Release date cannot be in the future.",
                new[] { context.MemberName! });
        }

        return ValidationResult.Success;
    }
}