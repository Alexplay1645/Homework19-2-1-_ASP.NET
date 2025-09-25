using System.ComponentModel.DataAnnotations;

namespace Homework19_2_1__ASP.NET.Models
{
    public class Review
    {
        public int Id { get; set; }

        [Required]
        public string ProductName { get; set; } = null!;

        [Required]
        [Range(1, 5)]
        public int Rating { get; set; }

        [Required]
        public string Comment { get; set; } = null!;

        public int UserId { get; set; }
        public User? User { get; set; }
    }
}
