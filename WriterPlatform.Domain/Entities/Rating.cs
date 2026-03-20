namespace WriterPlatform.Domain.Entities;
public class Rating
{
    public Guid Id { get; set; }
    public int Value { get; set; }
    public Guid WorkId { get; set; }
    public Work Work { get; set; }
    public Guid UserId { get; set; }
    public User User { get; set; }
}
