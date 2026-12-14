using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MvcMovie.Data;
using MvcMovie.Models;

namespace MvcMovie.Controllers;

[ApiController]
[Route("api/movies")]
[Authorize]
public sealed class ApiMoviesController : ControllerBase
{
    private readonly MvcMovieContext _context;

    public ApiMoviesController(MvcMovieContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Movie>>> GetMovies()
    {
        return Ok(await _context.Movie.ToListAsync());
    }
}
