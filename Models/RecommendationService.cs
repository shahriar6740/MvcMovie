using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MvcMovie.Data;

namespace MvcMovie.Models;

// Shared recommendation logic, used by both the Users MVC controller (Task 3)
// and the API controller (Task 4), so the rules only live in one place.
public static class RecommendationService
{
    // Returns null if the user doesn't exist. If the user exists but has no
    // ratings yet, FavoriteGenre is null and Recommendations is empty.
    public static async Task<RecommendationViewModel?> GetRecommendationsAsync(MvcMovieContext context, int userId)
    {
        var user = await context.AppUsers.FindAsync(userId);
        if (user == null)
        {
            return null;
        }

        var result = new RecommendationViewModel
        {
            UserId = user.Id,
            UserName = user.Name
        };

        // Movies this user has already rated (so we don't recommend them again).
        var ratedMovieIds = await context.UserRating
            .Where(r => r.UserId == userId)
            .Select(r => r.MovieId)
            .ToListAsync();

        if (ratedMovieIds.Count == 0)
        {
            return result; // nothing rated yet, so nothing to recommend
        }

        // 1. Find the genre this user has rated the most movies in.
        var favoriteGenre = await context.UserRating
            .Where(r => r.UserId == userId)
            .Join(context.Movie, r => r.MovieId, m => m.Id, (r, m) => m.Genre)
            .GroupBy(genre => genre)
            .OrderByDescending(g => g.Count())
            .ThenBy(g => g.Key) // deterministic tie-break
            .Select(g => g.Key)
            .FirstOrDefaultAsync();

        result.FavoriteGenre = favoriteGenre;
        if (favoriteGenre == null)
        {
            return result;
        }

        // 2. Movies in that genre the user has NOT rated.
        var candidateMovies = await context.Movie
            .Where(m => m.Genre == favoriteGenre && !ratedMovieIds.Contains(m.Id))
            .ToListAsync();

        if (candidateMovies.Count == 0)
        {
            return result;
        }

        // 3. Average star rating (across all users) for each candidate movie.
        var candidateIds = candidateMovies.Select(m => m.Id).ToList();
        var averageStarsByMovieId = await context.UserRating
            .Where(r => candidateIds.Contains(r.MovieId))
            .GroupBy(r => r.MovieId)
            .Select(g => new { MovieId = g.Key, Average = g.Average(r => r.Stars) })
            .ToDictionaryAsync(x => x.MovieId, x => x.Average);

        // 4. Sort by average stars (highest first) and take the top 2.
        result.Recommendations = candidateMovies
            .Select(m => new MovieRecommendation
            {
                Title = m.Title ?? string.Empty,
                AverageStars = averageStarsByMovieId.TryGetValue(m.Id, out var avg) ? avg : 0
            })
            .OrderByDescending(m => m.AverageStars)
            .Take(2)
            .ToList();

        return result;
    }
}
