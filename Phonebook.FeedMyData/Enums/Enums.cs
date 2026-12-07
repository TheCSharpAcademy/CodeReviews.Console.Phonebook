using System.ComponentModel.DataAnnotations;

namespace CodingTracker;

internal class Enums
{
  internal enum MenuChoice
  {
    [Display(Name = "View all your contacts")]
    viewItems,

    [Display(Name = "[green]Add[/] a contact")]
    addItem,

    [Display(Name = "[blue]Edit[/] a contact")]
    editItem,

    [Display(Name = "[red]Delete[/] a contact")]
    deleteItem,

    [Display(Name = "Exit")]
    exit,
  }
}