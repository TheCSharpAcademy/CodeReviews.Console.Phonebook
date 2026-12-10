using Phonebook.Config;
using Microsoft.EntityFrameworkCore.Design;

namespace Phonebook.Data;

// Is here only for EF migrations to know what it should do when getting CLI CMDS
// Necessary because of the 'Options' use (to do dependency injection)
internal sealed class PhonebookContextFactory
    : IDesignTimeDbContextFactory<PhonebookContext>
{
    public PhonebookContext CreateDbContext(string[] args)
    {
        return new PhonebookContext(ProjectConfig.ContextOptions);
    }
}