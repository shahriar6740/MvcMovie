using System.Linq;
using Microsoft.AspNetCore.Mvc;
using MvcMovie.Data;
using MvcMovie.Services;

namespace MvcMovie.Controllers;

public class UsersController : Controller
{
    private readonly MvcMovieContext _context;
    private readonly RecommendationService _recommendationService;

    public UsersController(MvcMovieContext context, RecommendationService recommendationService)
    {
        _context = context;
        _recommendationService = recommendationService;
    }

    // GET: /Users
    public IActionResult Index()
    {
        var users = _context.AppUser
            .OrderBy(u => u.Id)
            .ToList();

        return View(users);
    }

    // GET: /Users/Recommend/1
    public IActionResult Recommend(int id)
    {
        var viewModel = _recommendationService.GetRecommendationsForUser(id);
        if (viewModel == null)
        {
            return NotFound();
        }

        return View(viewModel);
    }
}