using SchoolProject.Domain.Commons;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SchoolProject.Domain.Entities
{
    public class Student : GeneralLocalizableEntity
    {
        public Student()
        {
            Subjects = new HashSet<StudentSubject>();
        }
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int StudID { get; set; }
        public string? NameAr { get; set; }
        public string? NameEn { get; set; }

        [StringLength(200)]
        public string? Address { get; set; }
        [StringLength(100)]
        public string? Phone { get; set; }
        public int? DID { get; set; }

        [ForeignKey("DID")]
        [InverseProperty("Students")]
        public virtual Department? Department { get; set; }

        [InverseProperty("Student")]
        public virtual ICollection<StudentSubject> Subjects { get; set; }
    }
}
