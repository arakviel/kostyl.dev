namespace ViberNotifier.Viber;

public static class UaPhone
{
    // "050 123-45-67", "+38 (050) 123 45 67", "380501234567" -> "+380501234567"
    public static bool TryNormalize(string? input, out string phone)
    {
        phone = "";
        if (string.IsNullOrWhiteSpace(input) || input.Any(c => !char.IsAsciiDigit(c) && !" +-()".Contains(c)))
            return false;

        var digits = string.Concat(input.Where(char.IsAsciiDigit));
        if (digits.Length == 10 && digits[0] == '0')
            digits = "38" + digits;

        if (digits.Length != 12 || !digits.StartsWith("380"))
            return false;

        phone = "+" + digits;
        return true;
    }
}
