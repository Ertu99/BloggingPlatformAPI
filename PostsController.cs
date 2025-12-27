using System.Collections.Immutable;
using Blogging_Platform_API.Data;
using Blogging_Platform_API.Entitites;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Blogging_Platform_API
{
    [Route("api/[controller]")]
    [ApiController]
    public class PostsController : ControllerBase
    {
        private readonly AppDbContext _context;
        
        public PostsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetPosts()
        {
            var posts = await _context.BlogPosts.ToListAsync();
            return Ok(posts);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetPost(int id)
        {
            var post = await _context.BlogPosts.FindAsync(id);

            if (post == null)
            {
                return NotFound("post bulunamadi");
            }

            return Ok(post);
        }

        [HttpPost]
        public async Task<IActionResult> CreatePost(BlogPost post)
        {
            post.CreatedAt = DateTime.UtcNow;
            
            _context.BlogPosts.Add(post);

            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetPosts), new { id = post.Id }, post);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UptadePost(int id, BlogPost updatedPost)
        {
            if (id != updatedPost.Id)
            {
                return BadRequest("idler eslesmiyor");
            }

            var existingPost = await _context.BlogPosts.FindAsync(id);
            if (existingPost == null)
            {
                return NotFound();
            }
            
            existingPost.Title = updatedPost.Title;
            existingPost.Content = updatedPost.Content;
            existingPost.Category = updatedPost.Category;
            existingPost.Tags = updatedPost.Tags;

            existingPost.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePost(int id)
        {
            var post = await _context.BlogPosts.FindAsync(id);
            if (post ==null)
                return NotFound("post bulunamadi");

            _context.BlogPosts.Remove(post);
            await _context.SaveChangesAsync();
            return NoContent();

        }
    }
}
