using System.ComponentModel.DataAnnotations;

namespace PublicTransport.Models
{
    public abstract class User
    {

        // Празен конструктор
        public User() { }
        public int Id { get; set; }

        [Required(ErrorMessage = "Username is required")]
        public string Username { get; set; }

        [EmailAddress]
        public string Email { get; set; }

        public string PasswordHash { get; set; }

        public UserRole Role { get; set; }

        public bool IsActive { get; set; } = true;
    }
}