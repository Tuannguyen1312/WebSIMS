using Microsoft.EntityFrameworkCore;
using WebSMS.BDContext.Entities;

namespace WebSMS.BDContect
{
    public class SIMSDBContext : DbContext
    {
        public SIMSDBContext(DbContextOptions<SIMSDBContext> options) : base(options) { }
       
        public DbSet<Courses> CoursesDb { get; set; } 
        public DbSet<Users> UsersDb { get; set; }


    }
}
