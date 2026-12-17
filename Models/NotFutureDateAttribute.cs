using System;
using System.ComponentModel.DataAnnotations;

namespace MvcMovie.Models;

public class NotFutureDateAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(
        object? value,
        ValidationContext validationContext)
    {
        if (value is DateTime date && date.Date > DateTime.Today)
        {
            return new ValidationResult(
                ErrorMessage ?? "Release date cannot be in the future.");
        }

        return ValidationResult.Success;
    }
}
