using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Mantu_Ecommerce_Project.Models.Menu
{
    public class Menu 
    {
        public int Id { get; set; }  
        [Required]
        public string Name { get; set; }
        public string Url { get; set; }
        public int Order {  get; set; } 
        public bool IsActive { get; set; }

        [DisplayName("Show in Header?")]
        public bool ShowInHeader { get; set; } = true;
        [DisplayName("Show in Footer?")]
        public bool ShowInFooter { get; set; } = false;
    }
}
