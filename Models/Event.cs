using System.ComponentModel.DataAnnotations;

namespace EventEaseApp
{
    public class Event
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Event name is required.")]
        [StringLength(100, ErrorMessage = "Event name cannot exceed 100 characters.")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Event date is required.")]
        public DateTime Date { get; set; }

        [Required(ErrorMessage = "Location is required.")]
        [StringLength(200, ErrorMessage = "Location cannot exceed 200 characters.")]
        public string Location { get; set; }

        // Attendance tracker
        public List<RegistrationModel> Attendees { get; set; } = new List<RegistrationModel>();
    }
}