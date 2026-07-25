using System.ComponentModel.DataAnnotations;

namespace YenThanh.API.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        [EmailAddress]
        [MaxLength(150)]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string FullName { get; set; } = string.Empty;

        public string Role { get; set; } = "Customer"; // "Admin", "Customer"

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
