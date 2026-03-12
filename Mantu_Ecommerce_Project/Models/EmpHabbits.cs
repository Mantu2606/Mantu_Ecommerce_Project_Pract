namespace Mantu_Ecommerce_Project.Models
{
    public class EmpHabbits
    {
        public int HabbitId {  get; set; } 
        public Habbits habbits { get; set; } 
        public int EmpId { get; set; } 
        public Employee employee { get; set; }  
    }
}
