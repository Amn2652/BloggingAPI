using BloggingAPI.Models.Blog;
using Microsoft.EntityFrameworkCore;

namespace BloggingAPI.Data
{
    public class BlogDbContext : DbContext
    {
        public BlogDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Blog> Blogs { get; set; }
    }
}
