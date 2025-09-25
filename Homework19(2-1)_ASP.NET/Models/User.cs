using System.ComponentModel.DataAnnotations;

namespace Homework19_2_1__ASP.NET.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        public string Username { get; set; } = null!;

        [Required]
        public string PasswordHash { get; set; } = null!;
    }
}
