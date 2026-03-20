using System.Xml.Linq;

namespace WriterPlatform.Domain.Entities;

public class User
{
    public Guid Id { get; set; }
    public string UserName { get; set; }
    public string Email { get; set; }
    public string PasswordHash { get; set; }
    public string Role { get; set; }
    public List<Work> Works { get; set; } = new();
    public List<Comment> Comments { get; set; } = new();
}
