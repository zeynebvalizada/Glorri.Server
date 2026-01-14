using Glorri.API.Models;
using Microsoft.EntityFrameworkCore;

namespace Glorri.API.Contexts
{
    public class AppDBContext:DbContext
    {
        public DbSet<Advertisement> Advertisements { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Company> Companies { get; set; }
        public DbSet<Contact> Contacts { get; set; }
        public DbSet<Industry> industries { get; set; }
        public AppDBContext(DbContextOptions<AppDBContext>options):base(options) 
        {
            
        }
    }
}
 