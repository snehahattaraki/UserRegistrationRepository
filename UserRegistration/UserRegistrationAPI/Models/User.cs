using System.ComponentModel.DataAnnotations;

namespace UserRegistrationAPI.Models
{
    public class User
    {
        public int Id { get; set; }
        [Required]
        public string LoginName { get; set; }
        [Required]
        public string Password { get; set; }
        public string FullName { get; set; }
    }
}
