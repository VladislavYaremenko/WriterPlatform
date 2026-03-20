namespace WriterPlatform.Domain.Entities;

public class Comment
{
    public Guid Id { get; set; }
    public string Text { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public Guid WorkId { get; set; }
    public Work Work { get; set; }
    public Guid UserId { get; set; }
    public User User { get; set; }
}