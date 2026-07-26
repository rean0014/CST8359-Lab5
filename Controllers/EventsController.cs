using Lab5.Data;
using Lab5.DTOs;
using Lab5.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Lab5.Controllers
{
    [ApiController]
    [Route("api/events")]
    public class EventsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public EventsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET /api/events
        [HttpGet]
        public IActionResult GetAll()
        {
            var events = _context.Events
                .Include(e => e.Attendees)
                .ToList();

            var result = events.Select(e => new EventDto
            {
                Id = e.Id,
                Title = e.Title,
                Description = e.Description,
                Date = e.Date,
                Location = e.Location,
                Attendees = e.Attendees.Select(a => new AttendeeDto
                {
                    Id = a.Id,
                    Name = a.Name,
                    Email = a.Email
                }).ToList()
            });

            return Ok(result);
        }

        // GET /api/events/1
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var ev = _context.Events
                .Include(e => e.Attendees)
                .FirstOrDefault(e => e.Id == id);

            if (ev == null) return NotFound();

            var result = new EventDto
            {
                Id = ev.Id,
                Title = ev.Title,
                Description = ev.Description,
                Date = ev.Date,
                Location = ev.Location,
                Attendees = ev.Attendees.Select(a => new AttendeeDto
                {
                    Id = a.Id,
                    Name = a.Name,
                    Email = a.Email
                }).ToList()
            };

            return Ok(result);
        }

        // POST /api/events
        [HttpPost]
        public IActionResult Create([FromBody] CreateEventDto dto)
        {
            if (string.IsNullOrEmpty(dto.Title))
                return BadRequest("Title is required.");

            var ev = new Event
            {
                Title = dto.Title,
                Description = dto.Description,
                Date = dto.Date,
                Location = dto.Location
            };

            _context.Events.Add(ev);
            _context.SaveChanges();

            return CreatedAtAction(nameof(GetById), new { id = ev.Id }, new EventDto
            {
                Id = ev.Id,
                Title = ev.Title,
                Description = ev.Description,
                Date = ev.Date,
                Location = ev.Location,
                Attendees = new List<AttendeeDto>()
            });
        }

        // PUT /api/events/1
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] UpdateEventDto dto)
        {
            var ev = _context.Events.FirstOrDefault(e => e.Id == id);
            if (ev == null) return NotFound();

            ev.Title = dto.Title;
            ev.Description = dto.Description;
            ev.Date = dto.Date;
            ev.Location = dto.Location;

            _context.SaveChanges();
            return NoContent();
        }

        // DELETE /api/events/1
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var ev = _context.Events
                .Include(e => e.Attendees)
                .FirstOrDefault(e => e.Id == id);

            if (ev == null) return NotFound();

            _context.Events.Remove(ev);
            _context.SaveChanges();
            return NoContent();
        }

        // POST /api/events/1/attendees
        [HttpPost("{eventId}/attendees")]
        public IActionResult RegisterAttendee(int eventId, [FromBody] RegisterAttendeeDto dto)
        {
            var ev = _context.Events.FirstOrDefault(e => e.Id == eventId);
            if (ev == null) return NotFound("Event not found.");

            var attendee = new Attendee
            {
                Name = dto.Name,
                Email = dto.Email,
                EventId = eventId
            };

            _context.Attendees.Add(attendee);
            _context.SaveChanges();

            return CreatedAtAction(nameof(GetById), new { id = eventId }, new AttendeeDto
            {
                Id = attendee.Id,
                Name = attendee.Name,
                Email = attendee.Email
            });
        }

        // DELETE /api/events/1/attendees/1
        [HttpDelete("{eventId}/attendees/{attendeeId}")]
        public IActionResult UnregisterAttendee(int eventId, int attendeeId)
        {
            var ev = _context.Events.FirstOrDefault(e => e.Id == eventId);
            if (ev == null) return NotFound("Event not found.");

            var attendee = _context.Attendees.FirstOrDefault(a => a.Id == attendeeId && a.EventId == eventId);
            if (attendee == null) return NotFound("Attendee not found.");

            _context.Attendees.Remove(attendee);
            _context.SaveChanges();
            return NoContent();
        }
    }
}