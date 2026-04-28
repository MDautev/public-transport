using Microsoft.EntityFrameworkCore;

namespace PublicTransport.Models.Database
{
    
    public class TransportDbContext : DbContext
    {
        
        public DbSet<Vehicle> Vehicles { get; set; }

        public DbSet<User> Users { get; set; }


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Използваме локална база данни, която идва вградена във Visual Studio
            optionsBuilder.UseSqlServer(@"Server=(localdb)\mssqllocaldb;Database=TransportDB;Trusted_Connection=True;");
        }

        // ТЕХНОЛОГИЯ 2: SEED DATABASE (С 15 ПРЕВОЗНИ СРЕДСТВА)
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Passenger>();
            modelBuilder.Entity<Driver>();
            modelBuilder.Entity<Controller>();

            modelBuilder.Entity<Vehicle>().HasData(
                // --- Линия 94 ---
                new Vehicle { Id = 1, RegNumber = "CB 1001 AT", DriverName = "Иван Иванов", Status = "Active", LineId = 94, CurrentLatitude = 42.6977, CurrentLongitude = 23.3219, LastUpdate = new DateTime(2024, 5, 10, 8, 0, 0) },
                new Vehicle { Id = 2, RegNumber = "CB 1002 AT", DriverName = "Георги Димитров", Status = "Active", LineId = 94, CurrentLatitude = 42.6855, CurrentLongitude = 23.3321, LastUpdate = new DateTime(2024, 5, 10, 8, 5, 0) },
                new Vehicle { Id = 3, RegNumber = "CB 1003 AT", DriverName = "Петър Тодоров", Status = "Maintenance", LineId = 94, CurrentLatitude = 42.6533, CurrentLongitude = 23.3522, LastUpdate = new DateTime(2024, 5, 10, 7, 30, 0) },

                // --- Линия 280 ---
                new Vehicle { Id = 4, RegNumber = "CB 2001 BT", DriverName = "Стефан Попов", Status = "Active", LineId = 280, CurrentLatitude = 42.6681, CurrentLongitude = 23.3401, LastUpdate = new DateTime(2024, 5, 10, 8, 10, 0) },
                new Vehicle { Id = 5, RegNumber = "CB 2002 BT", DriverName = "Николай Колев", Status = "Broken", LineId = 280, CurrentLatitude = 42.6712, CurrentLongitude = 23.3510, LastUpdate = new DateTime(2024, 5, 10, 8, 15, 0) },
                new Vehicle { Id = 6, RegNumber = "CB 2003 BT", DriverName = "Васил Василев", Status = "Active", LineId = 280, CurrentLatitude = 42.6655, CurrentLongitude = 23.3444, LastUpdate = new DateTime(2024, 5, 10, 8, 12, 0) },

                // --- Линия 76 ---
                new Vehicle { Id = 7, RegNumber = "CB 3001 CT", DriverName = "Димитър Илиев", Status = "Active", LineId = 76, CurrentLatitude = 42.6811, CurrentLongitude = 23.3144, LastUpdate = new DateTime(2024, 5, 10, 8, 20, 0) },
                new Vehicle { Id = 8, RegNumber = "CB 3002 CT", DriverName = "Тодор Николов", Status = "Maintenance", LineId = 76, CurrentLatitude = 42.6888, CurrentLongitude = 23.3100, LastUpdate = new DateTime(2024, 5, 10, 8, 0, 0) },

                // --- Линия 204 ---
                new Vehicle { Id = 9, RegNumber = "CB 4001 DT", DriverName = "Борис Борисов", Status = "Active", LineId = 204, CurrentLatitude = 42.6700, CurrentLongitude = 23.2900, LastUpdate = new DateTime(2024, 5, 10, 8, 25, 0) },
                new Vehicle { Id = 10, RegNumber = "CB 4002 DT", DriverName = "Ангел Ангелов", Status = "Broken", LineId = 204, CurrentLatitude = 42.6750, CurrentLongitude = 23.2850, LastUpdate = new DateTime(2024, 5, 10, 8, 30, 0) },

                // --- Линия 111 ---
                new Vehicle { Id = 11, RegNumber = "CB 5001 ET", DriverName = "Илия Стоянов", Status = "Active", LineId = 111, CurrentLatitude = 42.6200, CurrentLongitude = 23.3000, LastUpdate = new DateTime(2024, 5, 10, 8, 35, 0) },
                new Vehicle { Id = 12, RegNumber = "CB 5002 ET", DriverName = "Красимир Маринов", Status = "Active", LineId = 111, CurrentLatitude = 42.6250, CurrentLongitude = 23.3100, LastUpdate = new DateTime(2024, 5, 10, 8, 40, 0) },

                // --- Линия 83 ---
                new Vehicle { Id = 13, RegNumber = "CB 6001 FT", DriverName = "Марин Христов", Status = "Maintenance", LineId = 83, CurrentLatitude = 42.6900, CurrentLongitude = 23.2500, LastUpdate = new DateTime(2024, 5, 10, 7, 45, 0) },
                new Vehicle { Id = 14, RegNumber = "CB 6002 FT", DriverName = "Пламен Георгиев", Status = "Active", LineId = 83, CurrentLatitude = 42.6950, CurrentLongitude = 23.2600, LastUpdate = new DateTime(2024, 5, 10, 8, 50, 0) },

                // --- Линия 305 ---
                new Vehicle { Id = 15, RegNumber = "CB 7001 GT", DriverName = "Асен Миланов", Status = "Broken", LineId = 305, CurrentLatitude = 42.6600, CurrentLongitude = 23.3800, LastUpdate = new DateTime(2024, 5, 10, 8, 55, 0) }
            );
        }
    }
}