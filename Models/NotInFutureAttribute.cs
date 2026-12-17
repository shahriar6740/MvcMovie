using System.ComponentModel.DataAnnotations;

namespace MvcMovie.Models;

/// <summary>
/// Server-side check that a date is not in the future (today is allowed).
/// Runs during model binding, so it cannot be bypassed by turning off browser checks.
/// </summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
public class NotInFutureAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        // Missing values are [Required]'s job, not ours.
        if (value is DateTime date && date.Date > DateTime.Today)
        {
            return new ValidationResult(
                ErrorMessage ?? $"{validationContext.DisplayName} cannot be in the future.",
                [validationContext.MemberName!]);
        }

        return ValidationResult.Success;
    }
}
