using System.ComponentModel.DataAnnotations;

namespace Phonebook;

internal class Enums
{
  internal enum MenuChoice
  {
    [Display(Name = "Add a first Contact")]
    addFirstContact,

    [Display(Name = "[MediumPurple]View[/] contacts")]
    viewItems,

    [Display(Name = "[MediumPurple]Do a search[/]")]
    searchItems,

    [Display(Name = "[yellow]Manage[/] contacts")]
    manageContact,

    [Display(Name = "[yellow]Manage[/] categories")]
    manageCategories,

    [Display(Name = "Exit")]
    exit,
  }

  internal enum CrudSubMenuChoice
  {
    [Display(Name = "[MediumPurple]View[/] all")]
    viewAll,

    [Display(Name = "[MediumPurple]Do a search[/]")]
    searchFilter,

    [Display(Name = "[IndianRed]Delete[/] all")]
    deleteAll,

    [Display(Name = "Cancel")]
    exit,
  }

  internal enum CrudMenuChoice
  {

    [Display(Name = "[MediumPurple]View[/] items")]
    viewItem,

    [Display(Name = "[green]Add[/] items")]
    addItem,

    [Display(Name = "[blue]Edit[/] items")]
    editItem,

    [Display(Name = "[red]Delete[/] items")]
    deleteItem,

    [Display(Name = "Go back")]
    mainMenu,
  }

  internal enum MainMenuChoices
  {
    [Display(Name = "[MediumPurple]Study[/]")]
    study,

    [Display(Name = "[MediumPurple]View study[/] sessions")]
    studyView,

    [Display(Name = "Exit")]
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

    [Display(Name = "Category")]
    category,
  }

  internal enum ObjectType
  {
    contact,
    category
  }

  internal enum PhoneValidation
  {
    Valid,
    MissingPrefix,
    InvalidFormat,
    InvalidRegion
  }
}