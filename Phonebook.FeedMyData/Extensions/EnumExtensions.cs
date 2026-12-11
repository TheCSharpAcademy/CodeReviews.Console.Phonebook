using System.Reflection;
using System.ComponentModel.DataAnnotations;

namespace Phonebook.Extensions;

public static class EnumExtensions
{
  public static string GetDisplayName(this Enum value)
  {
    var member = value.GetType().GetMember(value.ToString())[0];

    return member
        .GetCustomAttribute<DisplayAttribute>()?
        .GetName()
        ?? value.ToString();
  }
}