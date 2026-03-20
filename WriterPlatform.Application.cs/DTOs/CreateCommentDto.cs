public class CreateCommentDto
{
    public string Text { get; set; }
    public Guid WorkId { get; set; }
    public Guid UserId { get; set; }
}