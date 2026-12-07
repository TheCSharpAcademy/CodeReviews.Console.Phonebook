using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace Phonebook.Data;

//Is here only for EF migrations to know what it should do when getting CLI CMDS
internal sealed class PhonebookContextFactory
    : IDesignTimeDbContextFactory<PhonebookContext>
{
    public PhonebookContext CreateDbContext(string[] args)
    {
        return new PhonebookContext(ProjectConfig.ContextOptions);
    }
}