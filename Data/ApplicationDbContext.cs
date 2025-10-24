using Microsoft.EntityFrameworkCore;
using Webapi1.Models;

namespace Webapi1.Data
{
    public class ApplicationDbContext:DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) :
            base(options) { }
        public DbSet<Doctor>Doctors { get; set; }
        public DbSet<Patient>Patients { get; set; }
    }
}
