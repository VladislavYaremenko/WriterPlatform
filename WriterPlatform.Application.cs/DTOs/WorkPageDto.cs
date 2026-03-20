public class WorkPageDto
{
    public Guid WorkId { get; set; }
    public string Title { get; set; }
    public string Genre { get; set; }
    public string AuthorName { get; set; }
    public int PageNumber { get; set; }
    public int TotalPages { get; set; }
    public string ContentPage { get; set; }
}