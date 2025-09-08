using ContactsManager.Entities;

namespace Repository
{
    public interface IPersonsRepo
    {
        public void Add(Person person);
        public void Delete(Person person);
        public void Delete(int id);
        public void Update(Person newPerson);
        public List<Person> GetAll();
        public List<Person> GetByCriteria(string criteria);
        public int GetMax();
        public Person GetById(int id);
        public Person GetByIdWithDetails(int personId);
        public void DeleteContact(int contactId);
        public void CreateContact(Contact Contact);
        public int GetContactsMaxId();
        public List<Person> GetAllPersonsWithContacts();

    }
}
