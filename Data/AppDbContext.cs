using Blogging_Platform_API.Entitites;
using Microsoft.EntityFrameworkCore;

namespace Blogging_Platform_API.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {}
    
    public DbSet<BlogPost> BlogPosts { get; set; }
}