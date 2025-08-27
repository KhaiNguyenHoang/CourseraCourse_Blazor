using System;
using System.Collections.Generic;


namespace EventEase.Models
{
    public class EventModel
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime Date { get; set; } = DateTime.Now.AddDays(7);
        public List<AttendeeModel> Attendees { get; set; } = new List<AttendeeModel>();
    }
}
