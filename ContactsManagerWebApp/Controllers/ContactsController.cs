using ContactsManager.Entities;
using ContactsManager.ServiceContract;
using Microsoft.AspNetCore.Mvc;
 

namespace ContactsManager.WebUI.Controllers
{
    public class ContactsController : Controller
    {
        private readonly IPersonsService _personService;
        public ContactsController(IPersonsService personService)
        {
            _personService = personService;
        }
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult PersonContacts(int personId)
        {
            var person = _personService.GetByIdWithDetails(personId);
            if (person == null)
                return RedirectToAction(nameof(Index));
            return View(person);
        }

        [HttpGet]
        public IActionResult DeleteContact(int id, int personId)
        {
            _personService.DeleteContact(id);
            return RedirectToAction(nameof(PersonContacts), new {personId= personId});
        }
        public IActionResult Create(int personId)
        {
            var model = new Contact() { PersonId = personId };
            return View(model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken] 
        public IActionResult CreateContact(Contact personContact)
        {
            try
            {
                ModelState.Remove("Id"); // حذف اعتبارسنجی برای Id
                ModelState.Remove("Person");
                if (!ModelState.IsValid)
                    return View("Create",personContact);

                _personService.CreateContact(personContact);
                return RedirectToAction(nameof(PersonContacts),"Contacts",new {personId=personContact.PersonId});
            }
            catch (Exception ex)
            {
                ViewBag.Error = "در ثبت تماس جدید خطا رخ داد\n" + ex.Message;
                return View("Create", personContact);
            }
            
        }
    }
}
