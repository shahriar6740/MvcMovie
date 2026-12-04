using Microsoft.EntityFrameworkCore;
using MvcMovie.Data;

namespace MvcMovie.Models;

public static class RecommendationService
{
    public static async Task<RecommendationResult?> GetAsync(MvcMovieContext context, int userId)
    {
        var user = await context.AppUser
            .Include(u => u.Ratings)
            .ThenInclude(r => r.Movie)
            .FirstOrDefaultAsync(u => u.Id == userId);

        if (user == null)
        {
            return null;
        }

        var genreCounts = user.Ratings
            .Where(r => r.Movie != null)
            .GroupBy(r => r.Movie!.Genre)
            .Select(g => new { Genre = g.Key, Count = g.Count() })
            .OrderByDescending(g => g.Count)
            .ThenBy(g => g.Genre)
            .ToList();

        if (genreCounts.Count == 0)
        {
            return new RecommendationResult
            {
                UserId = user.Id,
                UserName = user.Name,
                FavoriteGenre = "",
                Movies = new List<Recommendation>()
            };
        }

        var favoriteGenre = genreCounts[0].Genre;
        var ratedMovieIds = user.Ratings.Select(r => r.MovieId).ToHashSet();

        var movies = await context.Movie
            .Where(m => m.Genre == favoriteGenre && !ratedMovieIds.Contains(m.Id))
            .Select(m => new
            {
                m.Id,
                m.Title,
                AverageStars = context.UserRating
                    .Where(r => r.MovieId == m.Id)
                    .Select(r => (double?)r.Stars)
                    .Average() ?? 0
            })
            .OrderByDescending(m => m.AverageStars)
            .ThenBy(m => m.Title)
            .Take(2)
            .ToListAsync();

        return new RecommendationResult
        {
            UserId = user.Id,
            UserName = user.Name,
            FavoriteGenre = favoriteGenre ?? "",
            Movies = movies.Select(m => new Recommendation
            {
                Id = m.Id,
                Title = m.Title ?? "",
                AverageStars = Math.Round(m.AverageStars, 1)
            }).ToList()
        };
    }
}
