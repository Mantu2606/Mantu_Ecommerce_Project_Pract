using Mantu_Ecommerce_Project.Models;
using Mantu_Ecommerce_Project.Models.Menu;
using Microsoft.EntityFrameworkCore;

namespace Mantu_Ecommerce_Project.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        
        }
        public DbSet<Employee> employees { get; set; }  
        public DbSet<Department> departments { get; set; } 
        public DbSet<EmpHabbits> empHabbits { get; set; }
        public DbSet<Habbits> habbits { get; set; }   
        public DbSet<Menu> Menus { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<EmpHabbits>()
                .HasKey(eh => new { eh.EmpId, eh.HabbitId }); 
        }
    }
}
