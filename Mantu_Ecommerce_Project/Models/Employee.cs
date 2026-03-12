using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Mantu_Ecommerce_Project.Models
{
    public class Employee
    {
        public int Id { get; set;  }
        [Required]
        public string Name { get; set; }
        [Required]
        public string Email { get; set; } 
        public decimal Salary {  get; set; }
        [Display(Name = "Department") ]
        public int DepartmentId {  get; set; }

        [ForeignKey("DepartmentId")] 
        public Department departments {  get; set; } 

        public ICollection<EmpHabbits> empHabbits { get; set; }
    }
}
