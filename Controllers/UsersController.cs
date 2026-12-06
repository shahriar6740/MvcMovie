using System;
using System.Linq;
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
        var user = _context.AppUser.FirstOrDefault(u => u.Id == id);
        if (user == null)
        {
            return NotFound();
        }

        var allMovies = _context.Movie.ToList();
        var allRatings = _context.UserRating.ToList();

        var userRatings = allRatings
            .Where(r => r.UserId == id)
            .ToList();

        var ratedMovieIds = userRatings
            .Select(r => r.MovieId)
            .ToHashSet();

        // Determine favorite genre from the user's ratings
        var moviesById = allMovies.ToDictionary(m => m.Id);
        var favoriteGenre = userRatings
            .Where(r => moviesById.ContainsKey(r.MovieId) && !string.IsNullOrWhiteSpace(moviesById[r.MovieId].Genre))
            .GroupBy(r => moviesById[r.MovieId].Genre!)
            .OrderByDescending(g => g.Sum(r => r.Stars))
            .ThenByDescending(g => g.Average(r => r.Stars))
            .Select(g => g.Key)
            .FirstOrDefault() ?? "None";

        // Compute average stars per movie across all ratings
        var ratingsByMovie = allRatings
            .GroupBy(r => r.MovieId)
            .ToDictionary(g => g.Key, g => g.ToList());

        var unratedMovies = allMovies
            .Where(m => !ratedMovieIds.Contains(m.Id))
            .Select(m =>
            {
                var movieRatings = ratingsByMovie.TryGetValue(m.Id, out var list) ? list : null;
                var avg = movieRatings != null && movieRatings.Count > 0
                    ? Math.Round(movieRatings.Average(r => r.Stars), 1)
                    : 0.0;
                var count = movieRatings?.Count ?? 0;

                return new RecommendedMovieItem
                {
                    Title = m.Title ?? "Untitled",
                    Genre = m.Genre ?? "Unknown",
                    AverageStars = avg,
                    RatingCount = count
                };
            })
            .ToList();

        // Prioritize unrated movies in the favorite genre, then fill up to 2 from other unrated movies
        var inFavoriteGenre = unratedMovies
            .Where(m => string.Equals(m.Genre, favoriteGenre, StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(m => m.AverageStars)
            .ThenByDescending(m => m.RatingCount)
            .ThenBy(m => m.Title)
            .ToList();

        var others = unratedMovies
            .Where(m => !string.Equals(m.Genre, favoriteGenre, StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(m => m.AverageStars)
            .ThenByDescending(m => m.RatingCount)
            .ThenBy(m => m.Title)
            .ToList();

        var topTwo = inFavoriteGenre
            .Concat(others)
            .Take(2)
            .ToList();

        var viewModel = new UserRecommendationViewModel
        {
            UserId = user.Id,
            UserName = user.Name,
            FavoriteGenre = favoriteGenre,
            Recommendations = topTwo
        };

        return View(viewModel);
    }
}