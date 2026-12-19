using SchoolProject.Domain.Commons;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SchoolProject.Domain.Entities
{
    public class Student : GeneralLocalizableEntity
    {
        [Key]
        public int StudID { get; set; }
        public string NameAr { get; set; }
        public string NameEn { get; set; }

        [StringLength(200)]
        public string Address { get; set; }
        [StringLength(100)]
        public string Phone { get; set; }
        public int? DID { get; set; }

        [ForeignKey("DID")]
        public virtual Department Department { get; set; }
    }
}
