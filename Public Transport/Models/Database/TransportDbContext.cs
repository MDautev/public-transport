using Microsoft.EntityFrameworkCore;

namespace PublicTransport.Models.Database
{
    
    public class TransportDbContext : DbContext
    {
        
        public DbSet<Vehicle> Vehicles { get; set; }

        
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Използваме локална база данни, която идва вградена във Visual Studio
            optionsBuilder.UseSqlServer(@"Server=(localdb)\mssqllocaldb;Database=TransportDB;Trusted_Connection=True;");
        }
    }
}