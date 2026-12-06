using System;
using System.Linq;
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
        var user = _context.AppUser.FirstOrDefault(u => u.Id == userId);
        if (user == null)
        {
            return null;
        }

        var allMovies = _context.Movie.ToList();
        var allRatings = _context.UserRating.ToList();

        var userRatings = allRatings
            .Where(r => r.UserId == userId)
            .ToList();

        var ratedMovieIds = userRatings
            .Select(r => r.MovieId)
            .ToHashSet();

        var moviesById = allMovies.ToDictionary(m => m.Id);
        var favoriteGenre = userRatings
            .Where(r => moviesById.ContainsKey(r.MovieId) && !string.IsNullOrWhiteSpace(moviesById[r.MovieId].Genre))
            .GroupBy(r => moviesById[r.MovieId].Genre!)
            .OrderByDescending(g => g.Sum(r => r.Stars))
            .ThenByDescending(g => g.Average(r => r.Stars))
            .Select(g => g.Key)
            .FirstOrDefault() ?? "None";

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

        return new UserRecommendationViewModel
        {
            UserId = user.Id,
            UserName = user.Name,
            FavoriteGenre = favoriteGenre,
            Recommendations = topTwo
        };
    }
}