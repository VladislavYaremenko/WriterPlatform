using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WriterPlatform.Infrastructure.Data;
using WriterPlatform.Domain.Entities;

namespace WriterPlatform.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WorksController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public WorksController(ApplicationDbContext context)
    {
        _context = context;
    }
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var works = await _context.Works
            .Include(w => w.Author)
            .Include(w => w.Ratings)
            .Select(w => new GetWorkDto
            {
                Id = w.Id,
                Title = w.Title,
                Genre = w.Genre,
                Content = w.Content,
                CreatedAt = w.CreatedAt,
                AuthorName = w.Author.UserName,
                AverageRating = w.Ratings.Any() ? w.Ratings.Average(r => r.Value) : 0
            })
            .ToListAsync();

        return Ok(works);
    }
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var work = await _context.Works
            .Include(w => w.Comments)
            .FirstOrDefaultAsync(w => w.Id == id);

        if (work == null)
            return NotFound();

        return Ok(work);
    }
    [HttpGet("top")]
    public async Task<IActionResult> GetTop50()
    {
        var works = await _context.Works
            .Include(w => w.Author)
            .Include(w => w.Ratings)
            .Include(w => w.Comments)
            .OrderByDescending(w => w.Ratings.Any() ? w.Ratings.Average(r => r.Value) : 0)
            .ThenByDescending(w => w.Comments.Count)
            .Take(50)
            .Select(w => new GetWorkDto
            {
                Id = w.Id,
                Title = w.Title,
                Genre = w.Genre,
                Content = w.Content,
                CreatedAt = w.CreatedAt,
                AuthorName = w.Author.UserName,
                AverageRating = w.Ratings.Any() ? w.Ratings.Average(r => r.Value) : 0
            })
            .ToListAsync();

        return Ok(works);
    }
    [HttpPost]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateWorkDto dto)
    {
        var userExists = await _context.Users.AnyAsync(u => u.Id == dto.AuthorId);

        if (!userExists)
            return BadRequest("Author not found");

        var work = new Work
        {
            Id = Guid.NewGuid(),
            Title = dto.Title,
            Genre = dto.Genre,
            Content = dto.Content,
            AuthorId = dto.AuthorId,
            CreatedAt = DateTime.UtcNow
        };

        _context.Works.Add(work);
        await _context.SaveChangesAsync();

        return Ok(work);
    }
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var work = await _context.Works.FindAsync(id);

        if (work == null)
            return NotFound();

        _context.Works.Remove(work);
        await _context.SaveChangesAsync();

        return Ok();
    }
    [HttpGet("{id}/page")]
    public async Task<IActionResult> GetWorkPage(Guid id, int page = 1, int pageSize = 500)
    {
        var work = await _context.Works
            .Include(w => w.Author)
            .FirstOrDefaultAsync(w => w.Id == id);

        if (work == null) return NotFound();

        var totalLength = work.Content.Length;
        var totalPages = (int)Math.Ceiling((double)totalLength / pageSize);

        if (page < 1) page = 1;
        if (page > totalPages) page = totalPages;

        var contentPage = work.Content
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToArray();

        return Ok(new WorkPageDto
        {
            WorkId = work.Id,
            Title = work.Title,
            Genre = work.Genre,
            AuthorName = work.Author.UserName,
            PageNumber = page,
            TotalPages = totalPages,
            ContentPage = new string(contentPage)
        });
    }

}

