using Microsoft.EntityFrameworkCore;
using NZWalks.API.Models.Domain;

namespace NZWalks.API.Data
{
    public class NZWalksDbContext: DbContext
    {
        public NZWalksDbContext(DbContextOptions<NZWalksDbContext> dbContextOptions): base(dbContextOptions)
        {
            
        }

        public DbSet<Difficulty> Difficulties { get; set; }
        public DbSet<Region> Regions { get; set; }
        public DbSet<Walk> Walks { get; set; }
        public DbSet<Image> Images { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed data for Difficulties
            // Easy, medium, hard

            var difficulties = new List<Difficulty>()
            {
                new Difficulty()
                {
                    Id = Guid.Parse("8661cd8a-67d6-44d4-b09e-fdcff4af2a21"),
                    Name = "Easy"
                },
                new Difficulty()
                {
                    Id = Guid.Parse("f296144e-6d55-4e74-9b14-3772b2e4ad80"),
                    Name = "Medium"
                },
                new Difficulty()
                {
                    Id = Guid.Parse("d73a0c4e-a7ca-44ff-be01-3725db67a317"),
                    Name = "Hard"
                }
            };

            // Seed data to the Difficulties table
            modelBuilder.Entity<Difficulty>().HasData(difficulties);


            // Seed data for Regions
            // Auckland, Wellington, Christchurch, Northland, Canterbury
            var regions = new List<Region>()
            {
                new Region()
                {
                    Id = Guid.Parse("6db0a588-97d4-499d-aeeb-2c30e20babad"),
                    Code = "AKL",
                    Name = "Auckland",
                    RegionImageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/1/1d/Auckland_High_Court.jpg/640px-Auckland_High_Court.jpg"
                },
                new Region()
                {
                    Id = Guid.Parse("f45d1221-0bee-4772-896e-f700012e9866"),
                    Code = "WLG",
                    Name = "Wellington",
                    RegionImageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/f/f6/Parliament_House%2C_Wellington%2C_New_Zealand_%282010%29.jpg/640px-Parliament_House%2C_Wellington%2C_New_Zealand_%282010%29.jpg"
                },
                new Region()
                {
                    Id = Guid.Parse("36d66fdd-90df-44c3-8a0f-cfd1b7bb732c"),
                    Code = "CHC",
                    Name = "Christchurch",
                    RegionImageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/f/f3/Christchurch_Town_Hall_of_the_Performing_Arts%2C_New_Zealand.jpg/640px-Christchurch_Town_Hall_of_the_Performing_Arts%2C_New_Zealand.jpg"
                },
                new Region()
                {
                    Id = Guid.Parse("7f29472b-cac8-48ae-aa8c-4d0b34410ca8"),
                    Code = "NTL",
                    Name = "Northland",
                    RegionImageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/5/50/Northland_hills.jpg/640px-Northland_hills.jpg"
                },
                new Region()
                {
                    Id = Guid.Parse("d2693f6b-55cf-450d-8155-9eb15fb9a992"),
                    Code = "CANT",
                    Name = "Canterbury",
                    RegionImageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/a/a4/River_Stour_in_Canterbury%2C_England_-_May_08.jpg/640px-River_Stour_in_Canterbury%2C_England_-_May_08.jpg"
                }
            };

            // Seed data to the Regions table
            modelBuilder.Entity<Region>().HasData(regions);
        }
    }
}
