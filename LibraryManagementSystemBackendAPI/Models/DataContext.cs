using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystemBackendAPI.Models
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions<DataContext> options) : base(options)
        { }

        public DbSet<Book> Books { get; set; }
        public DbSet<Login> Logins { get; set; }
        public DbSet<User> Users { get; set; }

      
    }
}
