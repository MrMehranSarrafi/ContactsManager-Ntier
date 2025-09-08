using ContactsManager.DAL;
using ContactsManager.Entities;
using Microsoft.EntityFrameworkCore;
using System;

namespace Repository
{
    public class PersonsRepo : IPersonsRepo
    {
        private readonly ContactsManagerDB _db;

        public PersonsRepo(ContactsManagerDB db)
        {
            _db = db;
        }
        public void Add(Person person)
        {
            try
            {
                person.Id = GetMax();//NOT Identity(1,1)
                _db.Add(person);
                _db.SaveChanges();

            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }

        }

        public void Delete(Person person)
        {
            throw new NotImplementedException();
        }

        public void Delete(int id)
        {
            var deletingPerson = _db.Persons.Include(c=>c.Contacts).FirstOrDefault(p => p.Id == id);
            if (deletingPerson != null && deletingPerson.Contacts.Count==0)
            {
                _db.Persons.Remove(deletingPerson);
                _db.SaveChanges();
            }

        }


        public List<Person> GetAll()
        {
            return _db.Persons.Include(p => p.Contacts).ToList();
        }

        public List<Person> GetByCriteria(string criteria)
        {
            throw new NotImplementedException();
        }



        public void Update(Person newPerson)
        {
            try
            {
                var existingPerson = _db.Persons.FirstOrDefault(p => p.Id == newPerson.Id);
                if (existingPerson == null)
                {
                    throw new Exception("شخص مورد نظر یافت نشد.");
                }
                existingPerson.FirstName = newPerson.FirstName;
                existingPerson.LastName = newPerson.LastName;
                existingPerson.NationalCode = newPerson.NationalCode;
                _db.SaveChanges();

            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }
        }
        public int GetMax()
        {
            //return _db.Persons.Max(p=>p.Id)+1;//?exception if empty table.
            return (_db.Persons.Max(p => (int?)p.Id) ?? 0) + 1;//OK
            //OR
            //return _db.Persons.Any() ? _db.Persons.Max(p => p.Id) + 1 : 1;//OK

        }
        public Person GetById(int id)
        {
            return _db.Persons.FirstOrDefault(p => p.Id == id);
        }
        public Person GetByIdWithDetails(int personId)
        {
            return _db.Persons
                      .AsNoTracking()
                      .Include(p => p.Contacts)
                      .FirstOrDefault(p => p.Id == personId);
        }
        public void DeleteContact(int contactId)
        {
            var deletingContact = _db.Contacts.FirstOrDefault(c => c.Id == contactId);
            
            if (deletingContact != null)
            {
                
                _db.Contacts.Remove(deletingContact);
                _db.SaveChanges();
            }
        }
        public void CreateContact(Contact contact)
        {
            contact.Id = GetContactsMaxId();
            _db.Contacts.Add(contact);
            _db.SaveChanges();
        }
        public int GetContactsMaxId()
        {
            return _db.Contacts.Any() ? _db.Contacts.Max(c => c.Id) + 1 : 1;

        }
        public List<Person> GetAllPersonsWithContacts()
        {
            return _db.Persons
                .Include(p => p.Contacts)
                .OrderBy(p => p.LastName)
                .ThenBy(p => p.FirstName)
                .AsNoTracking()
                .ToList();
        }
        public List<Person> SearchPersons(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return GetAll();

            return _db.Persons
                .Where(p =>
                    p.FirstName.Contains(searchTerm) ||
                    p.LastName.Contains(searchTerm) ||
                    p.NationalCode.Equals(searchTerm)||
                    p.Contacts.Any(c=>c.Number.Equals(searchTerm)))
                .OrderBy(p => p.LastName)
                .ThenBy(p => p.FirstName)
                .AsNoTracking()
                .ToList();
        }
    }
}
