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

        // Find the genre with the most movies rated by this user.
        var favoriteGenre = userRatings
            .Where(r => moviesById.ContainsKey(r.MovieId))
            .GroupBy(r => moviesById[r.MovieId].Genre)
            .OrderByDescending(g => g.Count())
            .ThenBy(g => g.Key)
            .Select(g => g.Key)
            .FirstOrDefault();

        var ratingsByMovie = allRatings
            .GroupBy(r => r.MovieId)
            .ToDictionary(g => g.Key, g => g.ToList());

        // Find unrated movies in the favourite genre.
        var recommendations = allMovies
            .Where(m => !ratedMovieIds.Contains(m.Id))
            .Where(m => favoriteGenre != null && m.Genre == favoriteGenre)
            .Select(m =>
            {
                var movieRatings = ratingsByMovie.ContainsKey(m.Id)
                    ? ratingsByMovie[m.Id]
                    : null;

                return new RecommendedMovieItem
                {
                    Title = m.Title ?? "Untitled",
                    Genre = m.Genre ?? "Unknown",
                    AverageStars = movieRatings != null && movieRatings.Count > 0
                        ? Math.Round(movieRatings.Average(r => r.Stars), 1)
                        : 0.0,
                    RatingCount = movieRatings?.Count ?? 0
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
            FavoriteGenre = favoriteGenre ?? "None",
            Recommendations = recommendations
        };
    }
}