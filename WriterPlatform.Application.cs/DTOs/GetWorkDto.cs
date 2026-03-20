public class GetWorkDto
{
    public Guid Id { get; set; }
    public string Title { get; set; }
    public string Genre { get; set; }
    public string Content { get; set; }
    public DateTime CreatedAt { get; set; }
    public string AuthorName { get; set; }
    public double AverageRating { get; set; }
}