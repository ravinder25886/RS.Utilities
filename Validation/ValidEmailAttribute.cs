using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace RS.Utilities.Validation;

public class ValidEmailAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value == null)
        {
            return ValidationResult.Success;
        }

        string? email = value.ToString();

        if (string.IsNullOrWhiteSpace(email))
        {
            return ValidationResult.Success;
        }

        Regex regex = new Regex(
            @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
            RegexOptions.IgnoreCase);

        return !regex.IsMatch(email) ? new ValidationResult("Please enter a valid email address.") : ValidationResult.Success;
    }
}
