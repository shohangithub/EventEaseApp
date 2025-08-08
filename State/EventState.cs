
namespace EventEaseApp.State
{
    public class EventState
    {
        private List<Event> Events { get; set; } = new List<Event>();

        public EventState()
        {
            for (int i = 1; i <= 30; i++)
            {
                Events.Add(new Event
                {
                    Id = i,
                    Name = $"Sample Event {i}",
                    Date = DateTime.Now.AddDays(i * 2),
                    Location = $"Hall {(char)('A' + (i - 1) % 5)}"
                });
            }
        }

        public async Task<List<Event>> GetEventsAsync()
        {
            return await Task.FromResult(Events);
        }

        public async Task<Event?> GetEventByIdAsync(int id)
        {
            return await Task.FromResult(Events.FirstOrDefault(e => e.Id == id));
        }

        public void RegisterAttendee(int eventId, RegistrationModel registration)
        {
            if (registration == null || string.IsNullOrWhiteSpace(registration.Name) || string.IsNullOrWhiteSpace(registration.Email))
                return;
            var ev = Events.FirstOrDefault(e => e.Id == eventId);
            if (ev != null)
            {
                // Prevent duplicate registration by email
                if (!ev.Attendees.Any(a => a.Email.Equals(registration.Email, System.StringComparison.OrdinalIgnoreCase)))
                    ev.Attendees.Add(registration);
            }
        }

        public List<RegistrationModel> GetAttendees(int eventId)
        {
            var ev = Events.FirstOrDefault(e => e.Id == eventId);
            return ev?.Attendees ?? new List<RegistrationModel>();
        }
    }
}
