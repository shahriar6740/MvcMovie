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
        var users = await _context.AppUser.ToListAsync();
        return View(users);
    }


    public async Task<IActionResult> Recommend(int id)
    {
        var result = await GetRecommendationsAsync(id);

        if (result == null)
        {
            return NotFound();
        }

        return View(result);
    }

    [HttpGet("/api/users/{id}/recommendations")]
    public async Task<IActionResult> GetRecommendations(int id)
    {
        var result = await GetRecommendationsAsync(id);

        if (result == null)
        {
            return NotFound();
        }

        return Ok(result);
    }

    private async Task<RecommendationResult?> GetRecommendationsAsync(int id)
    {
        var user = await _context.AppUser.FindAsync(id);

        if (user == null)
        {
            return null;
        }

        var movies = await _context.Movie.ToListAsync();
        var ratings = await _context.UserRating.ToListAsync();

        var ratedMovieIds = ratings
            .Where(r => r.UserId == id)
            .Select(r => r.MovieId)
            .ToHashSet();

        var favoriteGenre = movies
            .Where(m => ratedMovieIds.Contains(m.Id))
            .GroupBy(m => m.Genre)
            .OrderByDescending(group => group.Count())
            .ThenBy(group => group.Key)
            .FirstOrDefault()?.Key ?? "";

        var recommendedMovies = movies
            .Where(m => m.Genre == favoriteGenre && !ratedMovieIds.Contains(m.Id))
            .Select(m => new RecommendedMovie
            {
                Title = m.Title ?? "",
                AverageStars = ratings
                    .Where(r => r.MovieId == m.Id)
                    .Select(r => (double)r.Stars)
                    .DefaultIfEmpty()
                    .Average()
            })
            .OrderByDescending(m => m.AverageStars)
            .ThenBy(m => m.Title)
            .Take(2)
            .ToList();

        return new RecommendationResult
        {
            UserId = user.Id,
            UserName = user.Name,
            FavoriteGenre = favoriteGenre,
            Movies = recommendedMovies
        };
    }

}