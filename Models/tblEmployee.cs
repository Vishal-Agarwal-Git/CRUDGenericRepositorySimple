using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CRUDGenericRepositorySimple.Models
{
    public class tblEmployee
    {
        [Key]
        public int Id { get; set; }
        //[MaxLength(30)]
        [Column(TypeName = "varchar(30)")]
        [Display(Name = "First Name")]
        public string FirstName { get; set; } = default!;
        //[StringLength(50)]
        [Column(TypeName = "varchar(30)")]
        [Display(Name = "Last Name")]
        public string? LastName { get; set; }
        [Column(TypeName = "varchar(1)")]
        public string Gender { get; set; } = default!;
        //[Column(TypeName ="Date")]
        [Display(Name = "Birth Date")]
        public DateOnly DOB { get; set; }
        //public DateTime DOB { get; set; }
        [Column(TypeName = "varchar(50)")]
        [Display(Name = "Father Name")]
        public string FatherName { get; set; } = default!;
        [Column(TypeName = "varchar(50)")]
        [Display(Name = "Mother Name")]
        public string MotherName { get; set; } = default!;
    }
}
