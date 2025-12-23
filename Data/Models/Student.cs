using System.ComponentModel.DataAnnotations;

namespace StudentManagementAPI.Data.Models
{
    public class Student
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string FirstName { get; set; } = null!;

        [Required]
        [MaxLength(100)]
        public string LastName { get; set; } = null!;

        [Required]
        [EmailAddress]
        [MaxLength(200)]
        public string Email { get; set; } = null!;

        [Range(16, 100, ErrorMessage = "Age must be at least 16")]
        public int Age { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
