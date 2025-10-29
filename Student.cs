using System.ComponentModel.DataAnnotations;

namespace StudentManagementSystem.Models
{
    public class Student
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Range(1, 8)]
        public int Semester { get; set; }

        [EmailAddress]
        public string? Email { get; set; }
    }
}
