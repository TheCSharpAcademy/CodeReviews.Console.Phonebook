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

        modelBuilder.Entity<Category>().HasData(new Category { CategoryId = 1, Name = "Uncategorized" });

        modelBuilder.Entity<Contact>()
            .HasOne(contact => contact.Category)
            .WithMany(category => category.Contacts)
            .HasForeignKey(contact => contact.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
