using Microsoft.EntityFrameworkCore;
using StudentManagementMVC.Models;
namespace StudentManagementMVC.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Student> Students { get; set; }

        //بنحدد فيه ازاااي ال context بيتصل بال database
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=DESKTOP-NM5GHK0;Database=StudentManagementDb;Trusted_Connection=True;TrustServerCertificate=True;");
        }

    }
}
