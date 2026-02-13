using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace School.data.Entities
{
    public partial class Department
    {

        [Key]
        public int DID { get; set; }
        [StringLength(500)]
        public string DName { get; set; }
        [InverseProperty("Department")]
        public virtual ICollection<Student> Students { get; set; } = new HashSet<Student>();
        [InverseProperty("Department")]

        public virtual ICollection<DepartmetSubject> DepartmentSubjects { get; set; } = new HashSet<DepartmetSubject>();
    }
}
