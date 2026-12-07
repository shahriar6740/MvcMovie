using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using MvcMovie.Data;
using MvcMovie.Models;

namespace MvcMovie.Services;

public class RecommendationService
{
    private readonly MvcMovieContext _context;

    public RecommendationService(MvcMovieContext context)
    {
        _context = context;
    }

    public UserRecommendationViewModel? GetRecommendationsForUser(int userId)
    {
        var user = _context.AppUser.AsNoTracking().FirstOrDefault(u => u.Id == userId);
        if (user == null)
        {
            return null;
        }

        var allMovies = _context.Movie.AsNoTracking().ToList();
        var allRatings = _context.UserRating.AsNoTracking().ToList();
        var moviesById = allMovies.ToDictionary(m => m.Id);

        // Movies this user has already rated.
        var ratedMovieIds = allRatings
            .Where(r => r.UserId == userId)
            .Select(r => r.MovieId)
            .ToHashSet();

        // STEP 1: favorite genre = genre with the MOST rated movies (ties -> alphabetical).
        var favoriteGenre = ratedMovieIds
            .Where(id => moviesById.ContainsKey(id) && !string.IsNullOrWhiteSpace(moviesById[id].Genre))
            .GroupBy(id => moviesById[id].Genre!.Trim(), StringComparer.OrdinalIgnoreCase)
            .OrderByDescending(g => g.Count())
            .ThenBy(g => g.Key, StringComparer.OrdinalIgnoreCase)
            .Select(g => g.Key)
            .FirstOrDefault();

        if (favoriteGenre == null)
        {
            return new UserRecommendationViewModel
            {
                UserId = user.Id,
                UserName = user.Name,
                FavoriteGenre = "None",
                Recommendations = new()
            };
        }

        // Average stars per movie, across ALL users.
        var statsByMovie = allRatings
            .GroupBy(r => r.MovieId)
            .ToDictionary(g => g.Key, g => (Avg: g.Average(r => r.Stars), Count: g.Count()));

        // STEP 2 + 3 + 4: unrated movies in that genre, best average first, top 2.
        var topTwo = allMovies
            .Where(m => !ratedMovieIds.Contains(m.Id)
                        && string.Equals(m.Genre?.Trim(), favoriteGenre, StringComparison.OrdinalIgnoreCase))
            .Select(m =>
            {
                statsByMovie.TryGetValue(m.Id, out var stats);
                return new RecommendedMovieItem
                {
                    Title = m.Title ?? "Untitled",
                    Genre = m.Genre ?? "Unknown",
                    AverageStars = Math.Round(stats.Avg, 1),
                    RatingCount = stats.Count
                };
            })
            .OrderByDescending(m => m.AverageStars)
            .ThenByDescending(m => m.RatingCount)
            .ThenBy(m => m.Title)
            .Take(2)
            .ToList();

        return new UserRecommendationViewModel
        {
            UserId = user.Id,
            UserName = user.Name,
            FavoriteGenre = favoriteGenre,
            Recommendations = topTwo
        };
    }
}