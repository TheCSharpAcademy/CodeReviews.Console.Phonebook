using Microsoft.EntityFrameworkCore;
using Phonebook.Extensions;

namespace Phonebook.Data;

internal class PhonebookContext : DbContext
{
    public DbSet<Contact> Contacts { get; set; }
    public DbSet<Category> Categories { get; set; }

    public PhonebookContext(DbContextOptions<PhonebookContext> options)
        : base(options) { }

    // Create content in a custom schema & Seed
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("phonebook");
        modelBuilder.Seed();
        modelBuilder.Entity<Contact>()
            .HasOne(c => c.IdContact)
            .OnDelete(DeleteBehavior.ClientCascade)
        //Continue here( cascading)
    }

    // DbContextOptionsBuilder is in 'ProjectConfig.cs'
}