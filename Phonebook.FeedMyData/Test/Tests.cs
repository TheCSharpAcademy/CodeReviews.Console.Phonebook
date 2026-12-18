using Phonebook.Services;
using TUnit.Assertions;
using TUnit.Core;

namespace Phonebook.FeedMyData.Tests;

internal class ContactValidatorTests
{
    [Test]
    [Arguments("person@example.com", true)]
    [Arguments("person@localhost", false)]
    [Arguments("not-an-email", false)]
    [Arguments("", false)]
    [Arguments(" ", false)]
    public async Task Email_ReturnsExpectedResult(string email, bool expected)
    {
        await Assert.That(ContactValidator.Email(email)).IsEqualTo(expected);
    }

    [Test]
    [Arguments("3310", Enums.PhoneValidation.MissingPrefix)]
    [Arguments("+612", Enums.PhoneValidation.InvalidFormat)]
    [Arguments("+33 1 58 58 58 58", Enums.PhoneValidation.Valid)]
    [Arguments("+33158585858", Enums.PhoneValidation.Valid)]
    [Arguments("+33-1-58-58-58-58 ", Enums.PhoneValidation.Valid)]
    [Arguments("+33-1-58-58$58-58 ", Enums.PhoneValidation.InvalidFormat)]
    public async Task Phone_ReturnsExpectedResult(string email, Enums.PhoneValidation expected)
    {
        await Assert.That(ContactValidator.Phone(email)).IsEqualTo(expected);
    }
}
