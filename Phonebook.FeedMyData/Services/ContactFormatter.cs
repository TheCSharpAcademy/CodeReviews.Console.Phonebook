using PhoneNumbers;
using Phonebook.Extensions;

namespace Phonebook.Services;

internal static class ContactFormatter
{
    public static string Phone(string input)
    {
        var phoneNumberUtil = PhoneNumberUtil.GetInstance();
        var phoneNumber = phoneNumberUtil.Parse(input, null);
        var formattedPhoneNumber = phoneNumberUtil.Format(phoneNumber, PhoneNumberFormat.INTERNATIONAL);

        return formattedPhoneNumber.ToString();
    }

    public static string Truncated(Contact contact)
    {
        return $"{contact.Surname.FixedLenght(20)} {contact.Lastname.FixedLenght(20)} {contact.Email.FixedLenght(40)} {contact.PhoneNumber.FixedLenght(20)} {contact.Category.Name.FixedLenght(20)}";
    }
}