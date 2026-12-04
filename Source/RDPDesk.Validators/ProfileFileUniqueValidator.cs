using System;
using System.Globalization;
using System.Linq;
using System.Windows.Controls;
using RDPDesk.Localization.Resources;
using RDPDesk.Profiles;

namespace RDPDesk.Validators;

public class ProfileFileUniqueValidator : ValidationRule
{
    public override ValidationResult Validate(object value, CultureInfo cultureInfo)
    {
        return ProfileManager.ProfileFiles.Any(x =>
            string.Equals(x.Name, value as string, StringComparison.OrdinalIgnoreCase))
            ? new ValidationResult(false, Strings.ProfileNameAlreadyExists)
            : ValidationResult.ValidResult;
    }
}