using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EventEase.Models;


namespace EventEase.Services
{
    public class EventService
    {
        private readonly List<EventModel> _events = new List<EventModel>();


        public EventService()
        {
            // Seed with sample
            _events.Add(new EventModel
            {
                Title = "Blazor Workshop",
                Description = "Learn Blazor basics and build interactive UIs.",
                Date = DateTime.Now.AddDays(5)
            });
        }


        public Task<List<EventModel>> GetAllAsync()
        {
            return Task.FromResult(_events.ToList());
        }


        public Task<EventModel> GetByIdAsync(Guid id)
        {
            var ev = _events.FirstOrDefault(e => e.Id == id);
            return Task.FromResult(ev);
        }


        public Task AddAttendeeAsync(Guid eventId, AttendeeModel attendee)
        {
            var ev = _events.FirstOrDefault(e => e.Id == eventId);
            if (ev == null) throw new Exception("Event not found");
            ev.Attendees.Add(attendee);
            return Task.CompletedTask;
        }


        public Task ToggleAttendanceAsync(Guid eventId, string attendeeId)
        {
            var ev = _events.FirstOrDefault(e => e.Id == eventId);
            var at = ev?.Attendees.FirstOrDefault(a => a.Id == attendeeId);
            if (at == null) throw new Exception("Attendee not found");
            at.IsPresent = !at.IsPresent;
            return Task.CompletedTask;
        }
    }
}
