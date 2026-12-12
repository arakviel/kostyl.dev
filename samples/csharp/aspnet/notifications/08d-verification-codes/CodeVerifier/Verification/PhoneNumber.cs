using System.Text.RegularExpressions;

namespace CodeVerifier.Verification;

public static partial class PhoneNumber
{
    // Gateway приймає формат E.164: «+», код країни, разом не більше 15 цифр
    public static bool TryNormalize(string? input, out string phone)
    {
        phone = Separators().Replace(input ?? "", "");
        if (phone.Length == 10 && phone.StartsWith('0'))
            phone = "+38" + phone;                      // 050… → +38050…

        return E164().IsMatch(phone);
    }

    [GeneratedRegex(@"[\s\-()]")]
    private static partial Regex Separators();

    [GeneratedRegex(@"^\+[1-9][0-9]{7,14}$")]
    private static partial Regex E164();
}
