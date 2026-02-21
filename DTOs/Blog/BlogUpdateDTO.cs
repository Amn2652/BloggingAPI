using System.ComponentModel.DataAnnotations;

namespace BloggingAPI.DTOs.Blog
{
    public class BlogUpdateDTO
    {
        [Required]
        public string BloggerName { get; set; } = string.Empty;

        [Required]
        public string BlogTitle { get; set; } = string.Empty;

        [Required]
        public string BlogDescription { get; set; } = string.Empty;

        public DateTime UpdatedAt { get; set; }
    }
}
