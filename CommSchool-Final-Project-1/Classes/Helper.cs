using System.Text.RegularExpressions;

namespace CommSchool_Final.Classes;

public abstract class Helper
{
    public static bool IsValidCreditCard(string cardNumber)
    {
        var pattern = @"^(?:4[0-9]{12}(?:[0-9]{3})?          # Visa
                         |  5[1-5][0-9]{14}                     # MasterCard
                         |  3[47][0-9]{13}                      # AmEx
                         |  6(?:011|5[0-9]{2})[0-9]{12})$       # Discover
                        ";

        return Regex.IsMatch(cardNumber, pattern, RegexOptions.IgnorePatternWhitespace);
    }

    public static bool IsValidExpiryDate(string expiry)
    {
        return Regex.IsMatch(expiry, @"^(0[1-9]|1[0-2])\/\d{2}$");
    }
}