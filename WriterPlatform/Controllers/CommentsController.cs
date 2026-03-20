using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WriterPlatform.Infrastructure.Data;
using WriterPlatform.Domain.Entities;

namespace WriterPlatform.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CommentsController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public CommentsController(ApplicationDbContext context)
    {
        _context = context;
    }
    [HttpPost]
    public async Task<IActionResult> Create(CreateCommentDto dto)
    {
        var userExists = await _context.Users.AnyAsync(u => u.Id == dto.UserId);
        var workExists = await _context.Works.AnyAsync(w => w.Id == dto.WorkId);

        if (!userExists)
            return BadRequest("User not found");

        if (!workExists)
            return BadRequest("Work not found");

        var comment = new Comment
        {
            Id = Guid.NewGuid(),
            Text = dto.Text,
            CreatedAt = DateTime.UtcNow,
            UserId = dto.UserId,
            WorkId = dto.WorkId
        };

        _context.Comments.Add(comment);
        await _context.SaveChangesAsync();

        return Ok(comment);
    }
    [HttpGet("work/{workId}")]
    public async Task<IActionResult> GetByWork(Guid workId)
    {
        var comments = await _context.Comments
            .Where(c => c.WorkId == workId)
            .Include(c => c.User)
            .Select(c => new GetCommentDto
            {
                Id = c.Id,
                Text = c.Text,
                CreatedAt = c.CreatedAt,
                UserName = c.User.UserName
            })
            .ToListAsync();

        return Ok(comments);
    }
}
