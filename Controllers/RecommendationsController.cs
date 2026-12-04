using Microsoft.AspNetCore.Mvc;
using MvcMovie.Data;
using MvcMovie.Models;

namespace MvcMovie.Controllers;

[ApiController]
[Route("api/users")]
public class RecommendationsController : ControllerBase
{
    private readonly MvcMovieContext _context;

    public RecommendationsController(MvcMovieContext context)
    {
        _context = context;
    }

    [HttpGet("{id}/recommendations")]
    public async Task<IActionResult> Get(int id)
    {
        var result = await RecommendationService.GetAsync(_context, id);
        if (result == null)
        {
            return NotFound();
        }

        return Ok(result);
    }
}
