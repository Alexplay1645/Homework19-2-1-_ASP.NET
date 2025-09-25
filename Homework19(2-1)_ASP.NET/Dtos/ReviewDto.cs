namespace Homework19_2_1__ASP.NET.Dtos
{
    public class ReviewDto
    {
        public int Id { get; set; }
        public string ProductName { get; set; } = null!;
        public int Rating { get; set; }
        public string Comment { get; set; } = null!;
        public string Username { get; set; } = null!;
    }
}
