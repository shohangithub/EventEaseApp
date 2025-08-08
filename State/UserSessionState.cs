namespace EventEaseApp
{
    public class UserSessionState
    {
        public string? Name { get; set; }
        public string? Email { get; set; }
        public bool Registered { get; set; }
        public List<Event> SelectedEvents { get; set; } = new();

        public bool IsAlreadyRegister(int eventId)
        {
            return SelectedEvents.Where(x => x.Id == eventId).Count() > 0;
        }
    }
}