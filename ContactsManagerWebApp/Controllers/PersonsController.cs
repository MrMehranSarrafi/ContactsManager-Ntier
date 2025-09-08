using ContactsManager.Entities;
using ContactsManager.ServiceContract;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace ContactsManager.WebUI.Controllers
{
    public class PersonsController : Controller
    {
        IPersonsService _personService;
        public PersonsController(IPersonsService personService)
        {
            _personService = personService;
        }
        public IActionResult Index()
        { 
            var persons = _personService.GetAll();
            return View(persons);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]//Prevents CSRF (Cross-Site Request Forgery) attacks.
        //مهاجم کاربر را فریب می‌دهد تا یک درخواست ناخواسته را به یک وب‌سایت معتبر ارسال کند، بدون اینکه کاربر از این اقدام آگاه باشد
        public IActionResult Create(Person person)
        {
            ModelState.Remove("Id"); // حذف اعتبارسنجی برای Id
            //Alternatively I can create a PersonViewModel class, without Id, and with the same data annotaions above other properties, just as like the Person data model class.
            if (!ModelState.IsValid)
                return View(person);

            var result = _personService.Add(person);
            TempData["result"] = JsonConvert.SerializeObject(result);
            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public IActionResult Delete(int id)
        {
            _personService.Delete(id);
            return RedirectToAction(nameof(Index));
        }
        public IActionResult Edit(int id)
        {
            var person = _personService.GetById(id);
            return View(person);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Person person)
        {
            OperationResult result = null;
            //var exsitingPerson = _personService.GetById(person.Id);
            //if(exsitingPerson == null)
            //    return NotFound();
            if(ModelState.IsValid)
            {
                result = _personService.Update(person);
                TempData["result"] = JsonConvert.SerializeObject(result);
                if (result.Success == true)
                {
                    return RedirectToAction(nameof(Index));
                }
                
            }
            return View(person);
        }
        public IActionResult ShowWithDetails(int personId)
        {
            var person =_personService.GetByIdWithDetails(personId);
            if(person == null)
                return RedirectToAction(nameof(Index));
            return View(person);
        }
        //Report:
        public IActionResult GetAllPersonsWithContacts()
        {
            var persons = _personService.GetAllPersonsWithContacts();
            return View("PersonsReport", persons);
        }
    }
}
