using CityInfo.API.Entities;
using Microsoft.EntityFrameworkCore;

namespace CityInfo.API.DbContexts;

public class CityInfoContext : DbContext
{
    public DbSet<City> Cities { get; set; }
    
    public DbSet<PointOfInterest> PointOfInterests { get; set; }

    public CityInfoContext(DbContextOptions<CityInfoContext> options) : base(options)
    {
        
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<City>()
            .HasData(
                new City("New York City")
                {
                    Id = 1,
                    Description = "The one with that big park."
                },
                new City("Antwerp")
                {
                    Id = 2,
                    Description = "The one with the cathedral that was never really finish"
                },
                new City("Paris")
                {
                    Id = 3,
                    Description = "The one with that big tower."
                });
        
        modelBuilder.Entity<PointOfInterest>()
            .HasData(
                new PointOfInterest("Central Park")
                {
                    Id = 1,
                    CityId = 1,
                    Description = "The most visited urban park in the United States."
                },
                new PointOfInterest("Empire State Building")
                {
                    Id = 2,
                    CityId = 1,
                    Description = "A 102-story skyscraper located in Midtown Manhattan."
                },
                // Additional New York POIs
                new PointOfInterest("Statue of Liberty")
                {
                    Id = 3,
                    CityId = 1,
                    Description = "A colossal neoclassical sculpture on Liberty Island in New York Harbor."
                },
                new PointOfInterest("Times Square")
                {
                    Id = 4,
                    CityId = 1,
                    Description = "A major commercial intersection and a hub of the Broadway theater district."
                },

                // Antwerp POIs (CityId = 2)
                new PointOfInterest("Cathedral of Our Lady")
                {
                    Id = 5,
                    CityId = 2,
                    Description = "The largest Gothic cathedral in the Benelux, housing several masterpieces by Rubens."
                },
                new PointOfInterest("Antwerp Central Station")
                {
                    Id = 6,
                    CityId = 2,
                    Description = "A grand, eclectic-style railway station widely regarded as one of the world's most beautiful."
                },

                // Paris POIs (CityId = 3)
                new PointOfInterest("Eiffel Tower")
                {
                    Id = 7,
                    CityId = 3,
                    Description = "The wrought-iron lattice tower on the Champ de Mars that has become a global icon of France."
                },
                new PointOfInterest("Louvre Museum")
                {
                    Id = 8,
                    CityId = 3,
                    Description = "The world's largest art museum and a historic monument in Paris, home to the Mona Lisa."
                }
            );
        
        base.OnModelCreating(modelBuilder);
    }
}