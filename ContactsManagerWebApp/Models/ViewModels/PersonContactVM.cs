namespace ContactsManager.WebUI.Models.ViewModels
{
    public class PersonContactVM
    {
        public int PersonId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string NationalCode { get; set; }
        public int ContactId { get; set; }
        public string PhoneNumber { get; set; }
        public int Type { get; set; }
        public string TypeName { get; set; }
    }
}
