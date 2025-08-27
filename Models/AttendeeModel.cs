using System.ComponentModel.DataAnnotations;


namespace EventEase.Models
{
    public class AttendeeModel
    {
        public string Id { get; set; } = System.Guid.NewGuid().ToString();


        [Required]
        public string Name { get; set; }


        [Required, EmailAddress]
        public string Email { get; set; }


        public bool IsPresent { get; set; } = false;
    }
}
