using System.ComponentModel.DataAnnotations;

namespace BloggingAPI.Models.Blog
{
    public class Blog
    {
        public Guid id {  get; set; }

        [Required]
        public string BloggerName { get; set; } = string.Empty;

        [Required]
        public string BlogTitle { get; set; } = string.Empty;

        [Required]
        public string BlogDescription { get; set;} = string.Empty;

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }
    }
}
