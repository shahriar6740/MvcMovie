using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MvcMovie.Data;
using MvcMovie.Models;

namespace MvcMovie.Controllers.Api;

/// <summary>
/// GET /api/movies  with header  Authorization: Bearer &lt;token&gt;  ->  movies as JSON.
/// No token, or an invalid/expired one -> 401.
/// </summary>
[ApiController]
[Route("api/movies")]
[Authorize]
public class MoviesApiController(MvcMovieContext context) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Movie>>> GetMovies() =>
        await context.Movie.AsNoTracking().OrderBy(m => m.Id).ToListAsync();
}
