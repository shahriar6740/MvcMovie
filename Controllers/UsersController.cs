using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MvcMovie.Data;
using MvcMovie.Models;

namespace MvcMovie.Controllers
{
    public class UsersController : Controller
    {
        private readonly MvcMovieContext _context;

        public UsersController(MvcMovieContext context)
        {
            _context = context;
        }

        // GET: Users
        public async Task<IActionResult> Index()
        {
            var users = await _context.AppUsers
                .OrderBy(u => u.Name)
                .ToListAsync();

            return View(users);
        }

        // GET: Users/Recommend/5 (shows the user's favorite genre and top 2 recommended movies)
        public async Task<IActionResult> Recommend(int id)
        {
            var result = await RecommendationService.GetRecommendationsAsync(_context, id);
            if (result == null)
            {
                return NotFound();
            }

            return View(result);
        }

        // TASK 4: GET /api/users/{id}/recommendations returns the same result
        [HttpGet("/api/users/{id}/recommendations")]
        public async Task<IActionResult> GetRecommendations(int id)
        {
            var result = await RecommendationService.GetRecommendationsAsync(_context, id);
            if (result == null)
            {
                return NotFound();
            }

            return Ok(result);
        }
    }
}
