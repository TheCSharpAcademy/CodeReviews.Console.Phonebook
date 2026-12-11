using System.ComponentModel.DataAnnotations;

namespace Phonebook;

internal class Enums
{
  internal enum MenuChoice
  {
    [Display(Name = "View all your contacts")]
    viewItems,

    [Display(Name = "[yellow]Search[/] a contact")]
    searchItems,

    [Display(Name = "[green]Add[/] contacts")]
    addItem,

    [Display(Name = "[blue]Edit[/] contacts")]
    editItem,

    [Display(Name = "[red]Delete[/] contacts")]
    deleteItem,

    [Display(Name = "Exit")]
    exit,
  }

  internal enum SubMenuChoice
  {
    [Display(Name = "Use a search filter")]
    searchFilter,

    [Display(Name = "View all")]
    viewAll,

    [Display(Name = "Delete all")]
    deleteAll,

    [Display(Name = "Cancel")]
    exit,
  }

  internal enum EditContact
  {
    [Display(Name = "Surname")]
    surname,

    [Display(Name = "Last name")]
    lastname,

    [Display(Name = "Email")]
    email,

    [Display(Name = "Phone number")]
    phoneNumber,
  }

  internal enum Validation
  {
    IsValid,
    InvalidEmail,
    InvalidPhoneMissingPrefix,
    InvalidPhoneFormat,
    InvalidPhoneRegion
  }
}