using System.Globalization;
using System.Windows.Controls;
using RDPDesk.Localization.Resources;
using RDPDesk.Utilities;

namespace RDPDesk.Validators;

public class PortValidator : ValidationRule
{
    public override ValidationResult Validate(object value, CultureInfo cultureInfo)
    {
        if (!int.TryParse(value as string, out var portNumber))
            return new ValidationResult(false, Strings.EnterValidPort);

        if (portNumber is > 0 and <= 65535)
            return ValidationResult.ValidResult;

        return new ValidationResult(false, Strings.EnterValidPort);
    }
}
