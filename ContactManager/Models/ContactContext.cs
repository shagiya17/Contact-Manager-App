using Microsoft.EntityFrameworkCore;

namespace ContactManager.Models
{
    public class ContactContext : DbContext
    {
        public ContactContext(DbContextOptions<ContactContext> options) : base(options)
        {
        }
        public DbSet<Contact> Contacts { get; set; } = null!;
        public DbSet<Category> Categories { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Category>().HasData(
                new Category { CategoryId = 1, Name = "Family" },
                new Category { CategoryId = 2, Name = "Friend" },
                new Category { CategoryId = 3, Name = "Work" }
            );

            modelBuilder.Entity<Contact>().HasData(
                new Contact
                {
                    ContactId = 1,
                    FirstName = "Mary Ellen",
                    LastName = "Walton",
                    PhoneNumber = "555-123-4567",
                    Email = "MaryEllen@yahoo.com",
                    CategoryId = 1,
                    DateAdded = new DateTime(2022, 9, 27, 14, 30, 0)
                },
                new Contact
                {
                    ContactId = 2,
                    FirstName = "Delores",
                    LastName = "Del Rio",
                    PhoneNumber = "555-987-6543",
                    Email = "delores@hotmail.com",
                    CategoryId = 2,
                    DateAdded = new DateTime(2022, 9, 27, 13, 20, 0)
                },
                new Contact
                {
                    ContactId = 3,
                    FirstName = "Efren",
                    LastName = "Herrera",
                    PhoneNumber = "555-456-7890",
                    Email = "efren@aol.com",
                    CategoryId = 3,
                    DateAdded = new DateTime(2022, 9, 27, 15, 45, 0)
                }
            );
        }
    }
}
