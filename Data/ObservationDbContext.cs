using Zenith.Models;
using Microsoft.EntityFrameworkCore;

namespace Zenith.Data
{
    public class ObservationDbContext : DbContext
    {
        public ObservationDbContext(
            DbContextOptions<ObservationDbContext> options) : base(options)
        {
        }

        public DbSet<Observation> Observations { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Observation>().HasData(

                new Observation
                {
                    ObservationId = 101,
                    Name = "Jupiter Observation",
                    City = "Morgantown",
                    State = "WV",
                    ObservationDate = new DateTime(2026, 12, 5),
                    ObservationType = "Planetary",
                    Description = "Observe Jupiter and its largest moons."
                },

                new Observation
                {
                    ObservationId = 102,
                    Name = "Orion Nebula",
                    City = "Charleston",
                    State = "WV",
                    ObservationDate = new DateTime(2026, 12, 6),
                    ObservationType = "Deep Space",
                    Description = "Observe the Orion Nebula using a telescope."
                },

                new Observation
                {
                    ObservationId = 103,
                    Name = "Geminid Meteor Shower",
                    City = "Pittsburgh",
                    State = "PA",
                    ObservationDate = new DateTime(2026, 12, 13),
                    ObservationType = "Meteor Shower",
                    Description = "Watch for meteors away from city lights."
                },

                new Observation
                {
                    ObservationId = 104,
                    Name = "Moon Photography",
                    City = "Denver",
                    State = "CO",
                    ObservationDate = new DateTime(2026, 12, 18),
                    ObservationType = "Astrophotography",
                    Description = "Capture detailed photographs of the lunar surface."
                },

                new Observation
                {
                    ObservationId = 105,
                    Name = "Andromeda Galaxy",
                    City = "Flagstaff",
                    State = "AZ",
                    ObservationDate = new DateTime(2026, 12, 10),
                    ObservationType = "Deep Space",
                    Description = "Observe the Andromeda Galaxy under dark skies."
                },

                new Observation
                {
                    ObservationId = 106,
                    Name = "Saturn Observation",
                    City = "Phoenix",
                    State = "AZ",
                    ObservationDate = new DateTime(2026, 12, 7),
                    ObservationType = "Planetary",
                    Description = "Attempt to observe Saturn and its rings."
                },

                new Observation
                {
                    ObservationId = 107,
                    Name = "Winter Constellations",
                    City = "Seattle",
                    State = "WA",
                    ObservationDate = new DateTime(2026, 12, 15),
                    ObservationType = "Stargazing",
                    Description = "Identify prominent winter constellations."
                },

                new Observation
                {
                    ObservationId = 108,
                    Name = "Night Sky Photography",
                    City = "Salt Lake City",
                    State = "UT",
                    ObservationDate = new DateTime(2026, 12, 12),
                    ObservationType = "Astrophotography",
                    Description = "Capture wide-angle photographs of the night sky."
                },

                new Observation
                {
                    ObservationId = 109,
                    Name = "Pleiades Star Cluster",
                    City = "Albuquerque",
                    State = "NM",
                    ObservationDate = new DateTime(2026, 12, 9),
                    ObservationType = "Deep Space",
                    Description = "Observe the Seven Sisters star cluster."
                },

                new Observation
                {
                    ObservationId = 110,
                    Name = "Beginner Stargazing",
                    City = "Morgantown",
                    State = "WV",
                    ObservationDate = new DateTime(2026, 12, 20),
                    ObservationType = "Stargazing",
                    Description = "Practice identifying stars and constellations."
                },

                new Observation
                {
                    ObservationId = 111,
                    Name = "Lunar Surface Study",
                    City = "Miami",
                    State = "FL",
                    ObservationDate = new DateTime(2026, 12, 22),
                    ObservationType = "Lunar",
                    Description = "Identify lunar craters and surface features."
                },

                new Observation
                {
                    ObservationId = 112,
                    Name = "Telescope Practice Session",
                    City = "Charleston",
                    State = "WV",
                    ObservationDate = new DateTime(2026, 12, 23),
                    ObservationType = "Stargazing",
                    Description = "Practice telescope alignment and focusing."
                }

            );
        }
    }
}