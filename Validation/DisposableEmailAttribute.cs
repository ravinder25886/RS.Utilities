using System.ComponentModel.DataAnnotations;

using RS.Utilities.Validation.Service;

namespace RS.Utilities.Validation;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false)]
public class DisposableEmailAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value == null)
        {
            // User didn't enter anything
            return new ValidationResult(ErrorMessage ?? "Please enter your email address.");
        }

        string? email = value.ToString();
        if (string.IsNullOrWhiteSpace(email))
        {
            // Email is empty or whitespace
            return new ValidationResult(ErrorMessage ?? "Email address cannot be empty.");
        }
        IDisposableEmailService? emailService = validationContext.GetService(
            typeof(RS.Utilities.Validation.Service.IDisposableEmailService)
        ) as RS.Utilities.Validation.Service.IDisposableEmailService ?? throw new InvalidOperationException(
                "IDisposableEmailService is not registered in DI. " +
                "Make sure you registered it and the namespace matches."
            );
        // 'email' is guaranteed non-null and non-whitespace here
        return emailService.IsDisposable(email)
            ? new ValidationResult(ErrorMessage ?? "Your email address is not valid or you are using a fake/disposable email address.")
            : ValidationResult.Success;
    }
}
