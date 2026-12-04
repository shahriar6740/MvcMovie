using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MvcMovie.Data;
using MvcMovie.Models;

namespace MvcMovie.Controllers;

public class UsersController : Controller
{
    private readonly MvcMovieContext _context;

    public UsersController(MvcMovieContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var users = await _context.AppUser.OrderBy(u => u.Name).ToListAsync();
        return View(users);
    }

    public async Task<IActionResult> Recommend(int id)
    {
        var result = await RecommendationService.GetAsync(_context, id);
        if (result == null)
        {
            return NotFound();
        }

        return View(result);
    }
}
