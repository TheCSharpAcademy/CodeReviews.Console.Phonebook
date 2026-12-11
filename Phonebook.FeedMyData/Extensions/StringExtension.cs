using PhoneNumbers;

namespace Phonebook.Extensions;

public static class StringExtensions
{
    public static string CleanCapitalization(this string value)
    {
        var firstLetterUpper = value.ToLower().Trim().First().ToString().ToUpper();
        return firstLetterUpper + value.Substring(1);
    }

    public static string CleanUp(this string value)
    {
        return value.Trim().ToLower();
    }

    public static string FixedLenght(this string value, int fixedLenght)
    {
        if (string.IsNullOrEmpty(value))
            return value;

        else if (value.Length < fixedLenght)
        {
            int difference = fixedLenght - value.Length;
            string addSpace = new string(' ', difference);
            return value + addSpace;
        }
        else if (value.Length > fixedLenght)
            return value.Substring(0, fixedLenght - 3) + "...";

        return value;
    }
}