using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ContactsManager.Entities
{
    public class Person
    {
        [Key]
        //[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        [StringLength(50)]
        public string? FirstName { get; set; }
        [Required(ErrorMessage ="نام خانوادگی را وارد نمایید.")]
        [StringLength(50)]
        public string LastName{ get; set; }
       
        [Required(ErrorMessage ="کد ملی را وارد نمایید.")]
        [StringLength(10)]
        public string NationalCode {  get; set; }

        //public virtual ICollection<Contact> Contacts { get; set; } = new();
        public virtual List<Contact> Contacts { get; set; } = new();
    }
}
