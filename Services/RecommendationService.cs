using System;
using System.Linq;
using MvcMovie.Data;
using MvcMovie.Models;

namespace MvcMovie.Services;

public class RecommendationService
{
    private const int RecommendationCount = 2;

    private readonly MvcMovieContext _context;

    public RecommendationService(MvcMovieContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Builds the recommendations for one user, or returns null if the user does not exist.
    ///   1. Favorite genre = the genre the user has rated the most movies in.
    ///      Ties: higher average stars the user gave in that genre, then genre name A-Z.
    ///   2. Candidates = movies in that genre the user has NOT rated.
    ///   3. Sort by average stars (all users), highest first.
    ///   4. Take the top 2.
    /// </summary>
    public UserRecommendationViewModel? GetRecommendationsForUser(int userId)
    {
        var user = _context.AppUser.FirstOrDefault(u => u.Id == userId);
        if (user == null)
        {
            return null;
        }

        // Step 1: favorite genre.
        var userRatings = _context.UserRating
            .Where(r => r.UserId == userId)
            .Select(r => new { r.MovieId, r.Stars, r.Movie!.Genre })
            .ToList();

        var favoriteGenre = userRatings
            .Where(r => !string.IsNullOrWhiteSpace(r.Genre))
            .GroupBy(r => r.Genre!, StringComparer.OrdinalIgnoreCase)
            .OrderByDescending(g => g.Count())
            .ThenByDescending(g => g.Average(r => r.Stars))
            .ThenBy(g => g.Key, StringComparer.OrdinalIgnoreCase)
            .Select(g => g.Key)
            .FirstOrDefault();

        var viewModel = new UserRecommendationViewModel
        {
            UserId = user.Id,
            UserName = user.Name,
            FavoriteGenre = favoriteGenre ?? "None"
        };

        if (favoriteGenre == null)
        {
            // The user has not rated anything yet, so there is nothing to base a recommendation on.
            return viewModel;
        }

        // Step 2: movies in the favorite genre that the user has not rated.
        var ratedMovieIds = userRatings.Select(r => r.MovieId).ToHashSet();

        var candidates = _context.Movie
            .Where(m => m.Genre != null && m.Genre.ToLower() == favoriteGenre.ToLower())
            .Select(m => new
            {
                m.Id,
                m.Title,
                m.Genre,
                Stars = _context.UserRating
                    .Where(r => r.MovieId == m.Id)
                    .Select(r => r.Stars)
                    .ToList()
            })
            .ToList()
            .Where(m => !ratedMovieIds.Contains(m.Id));

        // Steps 3 + 4: sort by exact average stars (round only for display), take the top 2.
        viewModel.Recommendations = candidates
            .Select(m => new
            {
                m.Title,
                m.Genre,
                Average = m.Stars.Count > 0 ? m.Stars.Average() : 0.0,
                Count = m.Stars.Count
            })
            .OrderByDescending(m => m.Average)
            .ThenByDescending(m => m.Count)
            .ThenBy(m => m.Title)
            .Take(RecommendationCount)
            .Select(m => new RecommendedMovieItem
            {
                Title = m.Title ?? "Untitled",
                Genre = m.Genre ?? string.Empty,
                AverageStars = Math.Round(m.Average, 1),
                RatingCount = m.Count
            })
            .ToList();

        return viewModel;
    }
}
