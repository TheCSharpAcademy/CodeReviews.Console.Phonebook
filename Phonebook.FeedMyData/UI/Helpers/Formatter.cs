using System.ComponentModel.DataAnnotations;
using PhoneNumbers;

namespace Phonebook;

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

internal static class Format
{
    public static string Phone(string input)
    {
        var phoneNumberUtil = PhoneNumberUtil.GetInstance();
        var phoneNumber = phoneNumberUtil.Parse(input, null);
        var formattedPhoneNumber = phoneNumberUtil.Format(phoneNumber, PhoneNumberFormat.INTERNATIONAL);

        return formattedPhoneNumber.ToString();
    }

    public static string ContactTruncated(Contact contact)
    {
        return $"{contact.Surname.FixedLenght(20)} {contact.Lastname.FixedLenght(20)} {contact.Email.FixedLenght(40)} {contact.PhoneNumber.FixedLenght(20)}";
    }
}