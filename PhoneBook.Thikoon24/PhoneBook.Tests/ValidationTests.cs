using PhoneBook.Helpers;

namespace PhoneBook.Tests;

[TestClass]
public class ValidationTests
{
    [TestMethod]
    [DataRow("Ada Lovelace", true)]
    [DataRow("  Ada  ", true)]
    [DataRow("Élodie", true)]
    [DataRow("", false)]
    [DataRow("   ", false)]
    [DataRow("Ada123", false)]
    [DataRow("Ada-Lovelace", false)]
    public void IsNameValid_ReturnsExpectedResult(string input, bool expected)
    {
        Assert.AreEqual(expected, Validation.IsNameValid(input));
    }

    [TestMethod]
    [DataRow("ada@example.com", true)]
    [DataRow("  ada@example.com  ", true)]
    [DataRow("", false)]
    [DataRow("   ", false)]
    [DataRow("not-an-email", false)]
    [DataRow("ada@", false)]
    public void IsEmailValid_ReturnsExpectedResult(string input, bool expected)
    {
        Assert.AreEqual(expected, Validation.IsEmailValid(input));
    }

    [TestMethod]
    [DataRow("+34635789845", "ES", true)]
    [DataRow("not a phone number", "ES", false)]
    [DataRow("", "ES", false)]
    [DataRow("   ", "ES", false)]
    public void IsPhoneNumberValid_ReturnsExpectedResult(string input, string region, bool expected)
    {
        Assert.AreEqual(expected, Validation.IsPhoneNumberValid(input, region));
    }
}
