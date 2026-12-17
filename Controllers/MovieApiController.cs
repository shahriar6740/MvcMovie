using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MvcMovie.Data;

namespace MvcMovie.Controllers;

[ApiController]
[Route("api/movies")]
[Authorize]
public class MoviesApiController(MvcMovieContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get() =>
        Ok(await db.Movie.AsNoTracking().ToListAsync());
}