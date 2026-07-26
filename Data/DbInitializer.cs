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
                    Title = "World Cup Final",
                    Description = "The final match of the 2026 FIFA World Cup.",
                    Date = new DateTime(2026, 07, 19),
                    Location = "New Jersey",
                    Attendees = new List<Attendee>
                    {
                        new Attendee { Name = "Lamine Yamal", Email = "lamine19@gmail.com" },
                        new Attendee { Name = "Leo Messi", Email = "messi10@gmail.com" }
                    }
                },
                new Event
                {
                    Title = "Ribfest",
                    Description = "Annual rib competition on Sparks Street.",
                    Date = new DateTime(2026, 5, 27),
                    Location = "Sparks Street",
                    Attendees = new List<Attendee>
                    {
                        new Attendee { Name = "Alice Brown", Email = "alice@gmail.com" },
                        new Attendee { Name = "Bob Green", Email = "bob@gmail.com" }
                    }
                },
                new Event
                {
                    Title = "Ferrari Festival",
                    Description = "A celebration of Ferrari cars and culture.",
                    Date = new DateTime(2026, 6, 19),
                    Location = "Preston Street",
                    Attendees = new List<Attendee>
                    {
                        new Attendee { Name = "Carlo Rossi", Email = "carlo@gmail.com" },
                        new Attendee { Name = "Maria Luca", Email = "maria@gmail.com" }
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