using Microsoft.EntityFrameworkCore;

namespace SchoolAPI.Models
{
    public class SchoolDbContext : DbContext
    {
        // Constructor passes options (connection string, provider) to the base DbContext
        public SchoolDbContext(DbContextOptions<SchoolDbContext> options) : base(options)
        {
        }

        // DbSet = represents the "Schools" table in the database
        public DbSet<School> Schools { get; set; }

        // Seed data: EF will insert these rows automatically on migration
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<School>().HasData(
                new School
                {
                    Id = 1,
                    Name = "ENISo",
                    Sections = "IA, GTE, GMP",
                    Director = "Mr. Director ENISo",
                    Rating = 3.5,
                    WebSite = "http://www.eniso.rnu.tn"
                },
                new School
                {
                    Id = 2,
                    Name = "ENIM",
                    Sections = "Mécanique, Énergétique, Textile",
                    Director = "Mr. Director ENIM",
                    Rating = 2.8
                    // WebSite intentionally omitted → will be NULL in DB
                    // Do NOT write: WebSite = null  — just omit it
                },
                new School
                {
                    Id = 3,
                    Name = "ENIT",
                    Sections = "Télécom, Info, Indus",
                    Director = "Mr. Director ENIT",
                    Rating = 4.0,
                    WebSite = "http://www.enit.rnu.tn"
                }
            );
        }
    }
}