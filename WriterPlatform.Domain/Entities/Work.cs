using System.Xml.Linq;
namespace WriterPlatform.Domain.Entities;
public class Work
{
    public Guid Id { get; set; }
    public string Title { get; set; }
    public string Genre { get; set; }
    public string Content { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public int Rating { get; set; } = 0;
    public Guid AuthorId { get; set; }
    public User Author { get; set; }
    public List<Comment> Comments { get; set; } = new();
    public List<Rating> Ratings { get; set; } = new();
}