using System.Globalization;
using System.Windows.Controls;
using RDPDesk.Localization.Resources;
using RDPDesk.Utilities;

namespace RDPDesk.Validators;

public class EmptyOrWindowsDomainValidator : ValidationRule
{
    public override ValidationResult Validate(object value, CultureInfo cultureInfo)
    {
        var domain = value as string;

        if (string.IsNullOrEmpty(domain))
            return ValidationResult.ValidResult;

        // For local authentication "." is a valid domain
        if (domain.Equals("."))
            return ValidationResult.ValidResult;

        return RegexHelper.HostnameOrDomainRegex().IsMatch(domain)
            ? ValidationResult.ValidResult
            : new ValidationResult(false, Strings.EnterValidDomain);
    }
}