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
        modelBuilder.Entity<Category>()
            .HasKey(c => c.IdCategory);
        modelBuilder.Entity<Contact>()
            .HasKey(c => c.IdContact);
        modelBuilder.Entity<Contact>()
            .HasOne(contact => contact.Category)
            .WithMany(category => category.Contacts)
            .HasForeignKey(contact => contact.IdCategory)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Contact>()
            .HasOne

        // .OnDelete(DeleteBehavior.ClientCascade)
        //Continue here( cascading)
    }

    // DbContextOptionsBuilder is in 'ProjectConfig.cs'
}