using Microsoft.EntityFrameworkCore;
using Phonebook.Extensions;

namespace Phonebook.Data;

internal class PhonebookContext : DbContext
{
    public DbSet<Contact> Contacts { get; set; }
    public DbSet<Category> Categories { get; set; }

    public PhonebookContext(DbContextOptions<PhonebookContext> options)
        : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("phonebook");

        modelBuilder.Entity<Category>()
            .HasKey(c => c.IdCategory);

        // Default category
        modelBuilder.Entity<Category>().HasData(
            new Category { IdCategory = 1, Name = "NA" });

        modelBuilder.Entity<Contact>()
            .HasKey(c => c.IdContact);

        modelBuilder.Entity<Contact>()
            .HasOne(contact => contact.Category)
            .WithMany(category => category.Contacts)
            .HasForeignKey(contact => contact.IdCategory)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Seed();
    }

    // DbContextOptionsBuilder is in 'ProjectConfig.cs'
}