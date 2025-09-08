using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContactsManager.Entities
{
    public enum ContactType : byte
    {
        [Display(Name = "تلفن ثابت")]
        Landline = 1,

        [Display(Name = "تلفن همراه")]
        Mobile = 2
    }
    public class Contact
    {

        [Key] //We use Fluent API in large-scale projects
        //[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        [StringLength(15)]
        [Required(ErrorMessage ="شماره تماس را وارد نمایید.")]
        public string Number { get; set; }//021-33334455 or 09199229248
        public ContactType Type { get; set; } = ContactType.Landline;
        [StringLength(50)]
        public string? Description { get; set; }
        [StringLength(10)]
        [RegularExpression(@"^0\d{0,9}$", ErrorMessage = "PreNumber must start with 0 and be up to 10 digits long.")]
        public string? PreNumber { get; set; }
        public int PersonId { get; set; }  // Foreign Key to Person
        [ForeignKey("PersonId")]
        public virtual Person Person { get; set; }
    }
}
