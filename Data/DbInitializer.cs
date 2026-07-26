using Lab5.Models;

namespace Lab5.Data
{
    public class DbInitializer
    {
        public static void Initialize(ApplicationDbContext context)
        {
            context.Database.EnsureCreated();

            if (context.Events.Any())
            {
                return;
            }

            var events = new Event[]
            {
                new Event
                {
                    Title = "Vancouver Train Trip",
                    Description = "Taking \"The Canadian\" train from Toronto to Vancouver on a 4 day train ride!",
                    Date = new DateTime(2026, 08, 23),
                    Location = "Toronto, ON",
                    Attendees = new List<Attendee>
                    {
                        new Attendee { Name = "Bianca R", Email = "iloveminecraft@gmail.com" },
                        new Attendee { Name = "David L", Email = "ilovesnowboard@gmail.com" }
                    }
                },
                new Event
                {
                    Title = "Germany Trip",
                    Description = "3 week trip to germany to visit family.",
                    Date = new DateTime(2026, 10, 10),
                    Location = "Dresden, DE",
                    Attendees = new List<Attendee>
                    {
                        new Attendee { Name = "Abuela", Email = "nonna1234@gmail.com" },
                        new Attendee { Name = "Tio", Email = "uncleNic@gmail.com" }
                    }
                },
                new Event
                {
                    Title = "Puerto Rico Trip",
                    Description = "A 10 day trip to San Juan & cruise for a mother and daughter getaway vacay.",
                    Date = new DateTime(2026, 11, 10),
                    Location = "San Juan, PR",
                    Attendees = new List<Attendee>
                    {
                        new Attendee { Name = "Bianca Again", Email = "ilovemymom@gmail.com" },
                        new Attendee { Name = "Chrystal R", Email = "bestmomever@gmail.com" }
                    }
                }
            };

            foreach (Event e in events)
            {
                context.Events.Add(e);
            }

            context.SaveChanges();
        }
    }
}