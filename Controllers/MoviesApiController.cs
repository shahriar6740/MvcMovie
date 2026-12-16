using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MvcMovie.Data;

namespace MvcMovie.Controllers;

[ApiController]
[Route("api/movies")]
public class MoviesApiController : ControllerBase
{
    private readonly MvcMovieContext _context;

    public MoviesApiController(MvcMovieContext context)
    {
        _context = context;
    }

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> GetMovies()
    {
        return Ok(await _context.Movie.ToListAsync());
    }
}
