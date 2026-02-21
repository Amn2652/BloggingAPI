using BloggingAPI.Data;
using BloggingAPI.DTOs.Blog;
using BloggingAPI.Models.Blog;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BloggingAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BlogController : ControllerBase
    {
        public BlogDbContext _dbContext;
        
        public BlogController(BlogDbContext dBContext)
        {
            _dbContext = dBContext;

        }

        [HttpPost]
        public async Task<IActionResult> CreateBlog([FromBody] BlogCreateDTO dto)
        {

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var blogToCreate = new Blog
            {
                BloggerName = dto.BloggerName,
                BlogDescription = dto.BlogDescription,
                BlogTitle = dto.BlogTitle,
                CreatedAt = DateTime.UtcNow
            };

            await _dbContext.AddAsync(blogToCreate);
            await _dbContext.SaveChangesAsync();

            return CreatedAtAction(nameof(GetBlog), new { id = blogToCreate.id }, blogToCreate);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetBlog(Guid id)
        {
            var blog = _dbContext.Blogs.FindAsync(id);
            if(blog == null)
            {
                return NotFound();
            }
            return Ok(blog);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var blogs = _dbContext.Blogs.ToList();
            if(!blogs.Any())
            {
                return Ok("there is not blog added");
            }

            return Ok(blogs);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> UpdateBlog([FromBody] BlogUpdateDTO dto,Guid id)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }


            var BlogToUpdate = _dbContext.Blogs.Find(id);

            if(BlogToUpdate is null)
            {
                return NotFound();
            }

            BlogToUpdate.BloggerName = dto.BloggerName;
            BlogToUpdate.BlogDescription = dto.BlogDescription;
            BlogToUpdate.BlogTitle = dto.BlogTitle;
            BlogToUpdate.UpdatedAt = DateTime.UtcNow;

            await _dbContext.SaveChangesAsync();
            return Ok(BlogToUpdate);
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> RemoveBlog(Guid id)
        {
            var BlogToDelete = _dbContext.Blogs.Find(id);

            if(BlogToDelete is null)
            {
                return NotFound();
            }

            _dbContext.Blogs.Remove(BlogToDelete);
            await _dbContext.SaveChangesAsync();

            return Ok(BlogToDelete);
        }
    }
}
