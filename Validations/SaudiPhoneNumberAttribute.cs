using System.ComponentModel.DataAnnotations;

namespace Club_App.Validations
{
    public class SaudiPhoneNumberAttribute : ValidationAttribute
    {
        public override bool IsValid(object value)
        {
            if (value == null) return true; // Null is allowed (nullable)

            var phoneNumber = value.ToString();
            // Saudi phone number validation: starts with 05 or +9665 followed by 8 digits
            return System.Text.RegularExpressions.Regex.IsMatch(phoneNumber, @"^(\+9665|05)[0-9]{8}$");
        }
    }
}
