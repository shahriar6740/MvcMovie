using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MvcMovie.Data;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MvcMovie.Models;

/// <summary>
/// Seeds movies, users and ratings. Each table is checked separately (by movie title,
/// user name and user+movie pair), so running the app any number of times never creates
/// duplicates and never touches rows that already exist.
///
/// Expected recommendations with this data:
///   Alex   - favorite Science Fiction -> Blade Runner (5.0), Arrival (4.5)
///   Jordan - favorite Comedy          -> Groundhog Day (5.0), The Grand Budapest Hotel (3.0)
///   Taylor - favorite Science Fiction -> The Martian (5.0), Interstellar (4.0)
/// </summary>
public static class SeedData
{
    private static Movie[] Movies() => new[]
    {
        // The original tutorial movies.
        Create("When Harry Met Sally", "1989-2-12", "Romantic Comedy", 7.99M, "PG"),
        Create("Ghostbusters ", "1984-3-13", "Comedy", 8.99M, "PG"),
        Create("Ghostbusters 2", "1986-2-23", "Comedy", 9.99M, "PG"),
        Create("Rio Bravo", "1959-4-15", "Western", 3.99M, "PG"),
        // Lab 3 additions.
        Create("The Martian", "2015-10-2", "Science Fiction", 9.99M, "PG-13"),
        Create("Interstellar", "2014-11-7", "Science Fiction", 10.99M, "PG-13"),
        Create("Arrival", "2016-11-11", "Science Fiction", 9.99M, "PG-13"),
        Create("Blade Runner", "1982-6-25", "Science Fiction", 7.99M, "R"),
        Create("Groundhog Day", "1993-2-12", "Comedy", 6.99M, "PG"),
        Create("The Grand Budapest Hotel", "2014-3-28", "Comedy", 8.99M, "R"),
        Create("Knives Out", "2019-11-27", "Mystery", 8.99M, "PG-13"),
    };

    private static readonly string[] UserNames = { "Alex", "Jordan", "Taylor" };

    private static readonly (string User, string Movie, int Stars)[] Ratings =
    {
        // Alex: 2 Science Fiction, 1 Mystery, 1 Comedy.
        ("Alex", "The Martian", 5),
        ("Alex", "Interstellar", 4),
        ("Alex", "Knives Out", 4),
        ("Alex", "The Grand Budapest Hotel", 3),
        // Jordan: 2 Comedy, 1 Science Fiction, 1 Western.
        ("Jordan", "Ghostbusters ", 5),
        ("Jordan", "Ghostbusters 2", 4),
        ("Jordan", "Arrival", 5),
        ("Jordan", "Rio Bravo", 3),
        // Taylor: 2 Science Fiction, 1 Comedy, 1 Romantic Comedy.
        ("Taylor", "Arrival", 4),
        ("Taylor", "Blade Runner", 5),
        ("Taylor", "Groundhog Day", 5),
        ("Taylor", "When Harry Met Sally", 4),
    };

    public static void Initialize(IServiceProvider serviceProvider)
    {
        using var context = new MvcMovieContext(
            serviceProvider.GetRequiredService<
                DbContextOptions<MvcMovieContext>>());

        SeedMovies(context);
        SeedUsers(context);
        SeedRatings(context);
    }

    private static void SeedMovies(MvcMovieContext context)
    {
        var existingTitles = context.Movie
            .Select(m => m.Title)
            .ToHashSet();

        var missing = Movies().Where(m => !existingTitles.Contains(m.Title)).ToList();
        if (missing.Count > 0)
        {
            context.Movie.AddRange(missing);
            context.SaveChanges();
        }
    }

    private static void SeedUsers(MvcMovieContext context)
    {
        var existingNames = context.AppUser
            .Select(u => u.Name)
            .ToHashSet();

        var missing = UserNames
            .Where(name => !existingNames.Contains(name))
            .Select(name => new AppUser { Name = name })
            .ToList();
        if (missing.Count > 0)
        {
            context.AppUser.AddRange(missing);
            context.SaveChanges();
        }
    }

    private static void SeedRatings(MvcMovieContext context)
    {
        // Look up the real database IDs; never assume IDs start at 1.
        var userIds = context.AppUser
            .AsEnumerable()
            .GroupBy(u => u.Name)
            .ToDictionary(g => g.Key, g => g.Min(u => u.Id));
        var movieIds = context.Movie
            .AsEnumerable()
            .Where(m => m.Title != null)
            .GroupBy(m => m.Title!)
            .ToDictionary(g => g.Key, g => g.Min(m => m.Id));

        var existingPairs = context.UserRating
            .Select(r => new { r.UserId, r.MovieId })
            .AsEnumerable()
            .Select(r => (r.UserId, r.MovieId))
            .ToHashSet();

        var missing = new List<UserRating>();
        foreach (var (user, movie, stars) in Ratings)
        {
            if (userIds.TryGetValue(user, out var userId)
                && movieIds.TryGetValue(movie, out var movieId)
                && existingPairs.Add((userId, movieId)))
            {
                missing.Add(new UserRating { UserId = userId, MovieId = movieId, Stars = stars });
            }
        }

        if (missing.Count > 0)
        {
            context.UserRating.AddRange(missing);
            context.SaveChanges();
        }
    }

    private static Movie Create(string title, string releaseDate, string genre, decimal price, string rating) =>
        new()
        {
            Title = title,
            ReleaseDate = DateTime.Parse(releaseDate),
            Genre = genre,
            Price = price,
            Rating = rating
        };
}
