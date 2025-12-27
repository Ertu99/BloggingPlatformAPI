using System.ComponentModel.DataAnnotations;

namespace Blogging_Platform_API.Entitites;

public class BlogPost
{
    public int Id { get; set; }
    
    [Required]
    [MaxLength(100)]
    public string Title { get; set; }
    
    [Required]
    public string Content { get; set; }
    
    public string Category { get; set; }

    public List<string> Tags { get; set; } = new List<string>();
    
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}