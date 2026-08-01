using CityInfo.API.Models;

namespace CityInfo.API;

public class CitiesDataStore
{
    public List<CityDto> Cities { get; set; }

    public static CitiesDataStore Current { get; } = new CitiesDataStore();
    
    public CitiesDataStore()
    {
        Cities = new List<CityDto>()
        {
            new CityDto()
            {
                Id = 1,
                Name = "Shiraz",
                Description = "Shiraz is a city in south-central Iran, known for its literary history and many gardens.",
                PointOfInterests = new List<PointOfInterestDto>()
                {
                    new PointOfInterestDto()
                    {
                        Id = 1,
                        Name = "Nasir al-Mulk Mosque",
                        Description = "This 19th-century mosque is notable " +
                                      "for its pink-tiled interior & colorful stained-glass windows."
                    },
                    new PointOfInterestDto()
                    {
                        Id = 2,
                        Name = "Vakil Bazaar",
                        Description = "Persian rugs, handicrafts, spices & other goods sold in a spacious historical market."
                    }
                }
            },

            new CityDto()
            {
                Id = 2,
                Name = "London",
                Description = "London, the capital of England and the United Kingdom, " +
                              "is a 21st-century city with history stretching back to Roman times.",
                PointOfInterests = new List<PointOfInterestDto>()
                {
                    new PointOfInterestDto()
                    {
                        Id = 3,
                        Name = "Tower Bridge",
                        Description = "Panoramic views from high-level walkways and behind-the-scenes " +
                                      "access to original lifting machinery."
                    }
                }
            },

            new CityDto()
            {
                Id = 3,
                Name = "Amsterdam",
                Description = "Amsterdam is the Netherlands’ capital, known for its artistic heritage, " +
                              "elaborate canal system and narrow houses with gabled facades.",
                PointOfInterests = new List<PointOfInterestDto>()
                {
                    new PointOfInterestDto()
                    {
                        Id = 4,
                        Name = "Van Gogh Museum",
                        Description = "Museum housing the world's largest collection of Van Gogh paintings, " +
                                      "alongside drawings & letters."
                    }
                }
            }
        };
    }
}