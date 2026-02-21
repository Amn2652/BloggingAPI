using System.ComponentModel.DataAnnotations;

namespace BloggingAPI.DTOs.Blog
{
    public class BlogCreateDTO
    {
        [Required]
        public string BloggerName { get; set; } = string.Empty;

        [Required]
        public string BlogTitle { get; set; } = string.Empty;

        [Required]
        public string BlogDescription { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }
    }
}
