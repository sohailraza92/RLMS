using Microsoft.EntityFrameworkCore;
using RLMS.API.Models;

namespace RLMS.API.Data
{
    public class LibraryDbContext : DbContext
    {
        public LibraryDbContext(DbContextOptions<LibraryDbContext> options)
            : base(options)
        {
        }

        public DbSet<Book> Books => Set<Book>();
        public DbSet<Member> Members => Set<Member>();
        public DbSet<User> Users => Set<User>();
    }
}