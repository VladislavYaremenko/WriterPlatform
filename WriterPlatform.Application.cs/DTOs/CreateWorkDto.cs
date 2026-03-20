public class CreateWorkDto
{
    public string Title { get; set; }
    public string Genre { get; set; }
    public string Content { get; set; }
    public Guid AuthorId { get; set; }
    public double AverageRating { get; set; }
}
