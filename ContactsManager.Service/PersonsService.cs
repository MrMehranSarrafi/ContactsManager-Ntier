using ContactsManager.Entities;
using ContactsManager.ServiceContract;
using ContactsManager;

using Repository;
using System;


namespace ContactsManager.Service
{
    public class PersonsService : IPersonsService
    {
        private IPersonsRepo _personsRepo;
        //public PersonsService()
        //{

        //}
        public PersonsService(IPersonsRepo personsRepo)
        {
            _personsRepo = personsRepo;
        }
        public OperationResult Add(Person person)
        {
            var result = new OperationResult();
            try
            {
                _personsRepo.Add(person);
                result.Success = true;
                result.Message = "اطلاعات شخص با موفقیت ثبت شد.";

            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = $"در ثبت اطلاعات خطا رخ داد./n {ex.Message}";

            }
            return result;
        }

        public void Delete(Person person)
        {
            throw new NotImplementedException();
        }

        public void Delete(int id)
        {
            _personsRepo.Delete(id);
        }

        public List<Person> GetAll()
        {
            return _personsRepo.GetAll();
        }

        public List<Person> GetByCriteria(string criteria)
        {
            throw new NotImplementedException();
        }

        public OperationResult Update(Person newPerson)
        {
            var result = new OperationResult();
            try
            {
                _personsRepo.Update(newPerson);
                result.Success = true;
                result.Message = "اطلاعات شخص با موفقیت آپدیت شد.";

            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = "در آپدیت خطا رخ داد.\n"+ex.Message;

            }
            return (result);
        }
        public int GetMax()
        {
            return _personsRepo.GetMax() + 1;
        }
        public Person GetById(int id)
        {
            return _personsRepo.GetById(id);
        }
        public Person GetByIdWithDetails(int personId)
        {
            return _personsRepo.GetByIdWithDetails(personId);
        }
        public void DeleteContact(int contactId)
        {
            _personsRepo.DeleteContact(contactId);
        }
        public void CreateContact(Contact Contact)
        {
            _personsRepo.CreateContact(Contact);
        }
        public List<Person> GetAllPersonsWithContacts()
        {
            return _personsRepo.GetAllPersonsWithContacts();
        }
    }
}
