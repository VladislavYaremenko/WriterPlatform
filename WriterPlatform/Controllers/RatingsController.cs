using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WriterPlatform.Infrastructure.Data;
using WriterPlatform.Domain.Entities;

namespace WriterPlatform.Api.Controllers;
[ApiController]
[Route("api/[controller]")]
public class RatingsController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public RatingsController(ApplicationDbContext context)
    {
        _context = context;
    }
    [HttpPost]
    public async Task<IActionResult> Rate(CreateRatingDto dto)
    {
        if (dto.Value < 0 || dto.Value > 100)
            return BadRequest("Rating must be between 0 and 100");

        var userExists = await _context.Users.AnyAsync(u => u.Id == dto.UserId);
        var workExists = await _context.Works.AnyAsync(w => w.Id == dto.WorkId);

        if (!userExists)
            return BadRequest("User not found");

        if (!workExists)
            return BadRequest("Work not found");
        var existingRating = await _context.Ratings
            .FirstOrDefaultAsync(r => r.UserId == dto.UserId && r.WorkId == dto.WorkId);

        if (existingRating != null)
        {
            existingRating.Value = dto.Value;
        }
        else
        {
            var rating = new Rating
            {
                Id = Guid.NewGuid(),
                Value = dto.Value,
                UserId = dto.UserId,
                WorkId = dto.WorkId
            };

            _context.Ratings.Add(rating);
        }

        await _context.SaveChangesAsync();

        return Ok("Rating saved");
    }
}