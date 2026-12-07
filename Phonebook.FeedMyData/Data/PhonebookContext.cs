using Microsoft.EntityFrameworkCore;

namespace Phonebook.Data;

internal class PhonebookContext : DbContext
{
    public DbSet<Contact> Contacts { get; set; }

    public PhonebookContext(DbContextOptions<PhonebookContext> options)
        : base(options) { }

    // Create content in a custom schema
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("phonebook");
    }

    // DbContextOptionsBuilder is in 'ProjectConfig.cs'
}