using System.ComponentModel.DataAnnotations;

namespace MvcMovie.Models;

public sealed class DateNotInFutureAttribute : ValidationAttribute
{
    public override bool IsValid(object? value)
    {
        return value is not DateTime releaseDate || releaseDate.Date <= DateTime.Today;
    }

    public override string FormatErrorMessage(string name)
    {
        return $"{name} cannot be in the future.";
    }
}