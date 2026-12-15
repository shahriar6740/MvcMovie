using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MvcMovie.Data;

namespace MvcMovie.Controllers;

[ApiController]
[Route("api/movies")]
[Authorize]
public class MoviesApiController : ControllerBase
{
    private readonly MvcMovieContext _context;

    public MoviesApiController(MvcMovieContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetMovies()
    {
        var movies = await _context.Movie
            .AsNoTracking()
            .ToListAsync();

        return Ok(movies);
    }
}