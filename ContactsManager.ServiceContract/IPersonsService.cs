using ContactsManager.Entities;
using System.Reflection.PortableExecutable;

namespace ContactsManager.ServiceContract
{
    public interface IPersonsService
    {
        public OperationResult Add(Person person);
        public void Delete(Person person);
        public void Delete(int personId);
        public OperationResult Update(Person newPerson);
        public List<Person> GetAll();
        public List<Person> GetByCriteria(string criteria);

        public int GetMax();
        public Person GetById(int id);
        public Person GetByIdWithDetails(int personId);
        public void DeleteContact(int contactId);
        public void CreateContact(Contact Contact);
        public List<Person> GetAllPersonsWithContacts();

    }
}
