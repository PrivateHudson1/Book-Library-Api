using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
       : base(options)
        {
        }


        public DbSet<AuthFK> AuthFK { get; set; }
        public DbSet<Authors> Authors { get; set; }
        public DbSet<Books> Books { get; set; }
        public DbSet<filesBooks> filesBooks { get; set; }
        public DbSet<EventParticipants> EventParticipants { get; set; }
        public DbSet<Events> Events { get; set; }
        public DbSet<Genres> Genres { get; set; }
        public DbSet<Loans> Loans { get; set; }
        public DbSet<Reservations> Reservations { get; set; }
        public DbSet<Reviews> Reviews { get; set; }
        public DbSet<Users> Users { get; set; }

    }
}
