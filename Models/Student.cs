using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace FirstSA_MVC.Models
{
    public class Student
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; }

        [Required, MaxLength(100), EmailAddress]
        public string Email { get; set; }

        [MaxLength(20)]
        public string Phone { get; set; }

        [Required]
        public string Password { get; set; }

        // Navigation
        public ICollection<Assignment>? Assignments { get; set; }
    }
}
