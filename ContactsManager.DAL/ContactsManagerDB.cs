using ContactsManager.Entities;
using Microsoft.EntityFrameworkCore;

namespace ContactsManager.DAL
{
    public class ContactsManagerDB : DbContext
    {
        public ContactsManagerDB()
        {

        }
        public ContactsManagerDB(DbContextOptions options) : base(options)
        {


        }

        public DbSet<Person> Persons { get; set; }
        public DbSet<Contact> Contacts { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //نکته :  Place of Fluent API configurations, instead of data annotation.
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Person>().ToTable("Persons");
            modelBuilder.Entity<Contact>().ToTable("Contacts");
            modelBuilder.Entity<Person>()
        .Property(p => p.Id)
        .ValueGeneratedNever(); // Prevents Identity
            modelBuilder.Entity<Contact>()
        .Property(c => c.Id)
        .ValueGeneratedNever(); // Prevents Identity
            //Seed initial data:
            modelBuilder.Entity<Person>().HasData(
                new Person() { Id = 1, FirstName = "مهران", LastName = "صرافی", NationalCode = "1234567890" }
                );

            modelBuilder.Entity<Contact>().HasData(
                new Contact() { Id = 1, Number = "09199229248", Type = ContactType.Mobile, PersonId = 1 },
                new Contact() { Id = 2, Number = "021-33353327", Type = ContactType.Landline, PersonId = 1 }
                );

        }

    }
}
