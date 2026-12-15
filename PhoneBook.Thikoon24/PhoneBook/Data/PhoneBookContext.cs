using Microsoft.EntityFrameworkCore;
using PhoneBook.Models;

namespace PhoneBook.Data;

internal class PhoneBookContext(DbContextOptions<PhoneBookContext> options) : DbContext(options)
{
    public DbSet<Contact> Contacts { get; set; }
    public DbSet<Category> Categories { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Contact>()
            .HasIndex(contact => contact.Email)
            .IsUnique();

        modelBuilder.Entity<Category>()
            .HasIndex(category => category.Name)
            .IsUnique();

        modelBuilder.Entity<Category>().HasData(
            new Category { CategoryId = 1, Name = "Uncategorized" },
            new Category { CategoryId = 2, Name = "Family" },
            new Category { CategoryId = 3, Name = "Friends" },
            new Category { CategoryId = 4, Name = "Work" });

        modelBuilder.Entity<Contact>().HasData(
            new Contact
            {
                ContactId = 1,
                Name = "Alex Morgan",
                Email = "alex.morgan@example.com",
                PhoneNumber = "+34623458575",
                CategoryId = 2
            },
            new Contact
            {
                ContactId = 2,
                Name = "Jordan Lee",
                Email = "jordan.lee@example.com",
                PhoneNumber = "+34635664321",
                CategoryId = 3
            },
            new Contact
            {
                ContactId = 3,
                Name = "Casey Patel",
                Email = "casey.patel@example.com",
                PhoneNumber = "+34622472864",
                CategoryId = 4
            });

        modelBuilder.Entity<Contact>()
            .HasOne(contact => contact.Category)
            .WithMany(category => category.Contacts)
            .HasForeignKey(contact => contact.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
