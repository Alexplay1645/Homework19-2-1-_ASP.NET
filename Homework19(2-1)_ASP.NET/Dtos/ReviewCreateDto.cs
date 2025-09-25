using System.ComponentModel.DataAnnotations;

namespace Homework19_2_1__ASP.NET.Dtos
{
    public class ReviewCreateDto
    {
        [Required(ErrorMessage = "ProductNameRequired")]
        public string ProductName { get; set; } = null!;

        [Range(1, 5, ErrorMessage = "RatingRange")]
        public int Rating { get; set; }

        [Required(ErrorMessage = "CommentRequired")]
        public string Comment { get; set; } = null!;
    }
}
