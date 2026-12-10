namespace InnValidator.Services;

public static class InnValidationService
{
    private static readonly int[] TenDigitWeights = [2, 4, 10, 3, 5, 9, 4, 6, 8];
    private static readonly int[] ElevenDigitWeights = [7, 2, 4, 10, 3, 5, 9, 4, 6, 8];
    private static readonly int[] TwelveDigitWeights = [3, 7, 2, 4, 10, 3, 5, 9, 4, 6, 8];

    public static bool IsValid(string? inn)
    {
        if (string.IsNullOrEmpty(inn) || (inn.Length != 10 && inn.Length != 12))
            return false;

        if (!inn.All(char.IsAsciiDigit))
            return false;

        var digits = inn.Select(c => c - '0').ToArray();

        return inn.Length == 10
            ? Check(digits, TenDigitWeights, 9)
            : Check(digits, ElevenDigitWeights, 10) && Check(digits, TwelveDigitWeights, 11);
    }

    private static bool Check(int[] digits, int[] weights, int checkIndex)
    {
        var sum = 0;
        for (var i = 0; i < weights.Length; i++)
            sum += digits[i] * weights[i];

        return sum % 11 % 10 == digits[checkIndex];
    }
}
