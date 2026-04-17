using Microsoft.EntityFrameworkCore;
using pr1blazorapi.Models;

namespace pr1blazorapi.Data
{
    public class ContextDb : DbContext
    {
        public ContextDb(DbContextOptions options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Movie> Movies { get; set; }
        public DbSet<Genre> Genres { get; set; }
        public DbSet<MovieMessage> MovieMessages { get; set; }
        public DbSet<PrivateMessage> PrivateMessages { get; set; }
    }
}
