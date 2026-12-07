using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MvcMovie.Data;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MvcMovie.Models;

public static class SeedData
{
    private static readonly (string Title, DateTime Release, string Genre, decimal Price, string Rating)[] SeedMovies =
    {
        ("When Harry Met Sally", new DateTime(1989, 2, 12),  "Romantic Comedy", 7.99M,  "PG"),
        ("Ghostbusters",         new DateTime(1984, 3, 13),  "Comedy",          8.99M,  "PG"),
        ("Ghostbusters 2",       new DateTime(1986, 2, 23),  "Comedy",          9.99M,  "PG"),
        ("Rio Bravo",            new DateTime(1959, 4, 15),  "Western",         3.99M,  "PG"),
        ("The Martian",          new DateTime(2015, 10, 2),  "Sci-Fi",          9.99M,  "PG-13"),
        ("Interstellar",         new DateTime(2014, 11, 7),  "Sci-Fi",          10.99M, "PG-13"),
        ("Arrival",              new DateTime(2016, 11, 11), "Sci-Fi",          9.99M,  "PG-13"),
        ("Blade Runner 2049",    new DateTime(2017, 10, 6),  "Sci-Fi",          10.99M, "R"),
        ("Dune",                 new DateTime(2021, 10, 22), "Sci-Fi",          11.99M, "PG-13"),
        ("Groundhog Day",        new DateTime(1993, 2, 12),  "Comedy",          6.99M,  "PG"),
        ("Airplane!",            new DateTime(1980, 7, 2),   "Comedy",          6.99M,  "PG"),
        ("Knives Out",           new DateTime(2019, 11, 27), "Mystery",         8.99M,  "PG-13"),
    };

    private static readonly string[] SeedUsers = { "Alex", "Jordan", "Taylor" };

    private static readonly (string User, string Movie, int Stars)[] SeedRatings =
    {
        // Alex: favorite genre Sci-Fi -> recommends Arrival, Dune
        ("Alex",   "The Martian",          5),
        ("Alex",   "Interstellar",         4),
        ("Alex",   "Groundhog Day",        4),
        ("Alex",   "Knives Out",           3),
        // Jordan: favorite genre Comedy -> recommends Groundhog Day, Airplane!
        ("Jordan", "Ghostbusters",         4),
        ("Jordan", "Ghostbusters 2",       5),
        ("Jordan", "Rio Bravo",            2),
        // Taylor: favorite genre Sci-Fi -> recommends The Martian, Interstellar
        ("Taylor", "Arrival",              5),
        ("Taylor", "Dune",                 4),
        ("Taylor", "When Harry Met Sally", 5),
        ("Taylor", "Airplane!",            3),
    };

    public static void Initialize(IServiceProvider serviceProvider)
    {
        using var context = new MvcMovieContext(
            serviceProvider.GetRequiredService<DbContextOptions<MvcMovieContext>>());

        // 1. Movies: add only titles that are missing (trim + case-insensitive).
        var existingTitles = context.Movie.Select(m => m.Title).ToList()
            .Where(t => t != null)
            .Select(t => t!.Trim())
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        foreach (var m in SeedMovies)
        {
            if (existingTitles.Add(m.Title))
            {
                context.Movie.Add(new Movie
                {
                    Title = m.Title,
                    ReleaseDate = m.Release,
                    Genre = m.Genre,
                    Price = m.Price,
                    Rating = m.Rating
                });
            }
        }
        context.SaveChanges();

        // 2. Users: add only names that are missing.
        var existingNames = context.AppUser.Select(u => u.Name).ToList()
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        foreach (var name in SeedUsers)
        {
            if (existingNames.Add(name))
            {
                context.AppUser.Add(new AppUser { Name = name });
            }
        }
        context.SaveChanges();

        // 3. Ratings: make the seed users' ratings match the list exactly.
        var userIds = context.AppUser.ToList()
            .Where(u => SeedUsers.Contains(u.Name, StringComparer.OrdinalIgnoreCase))
            .GroupBy(u => u.Name, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.Min(u => u.Id), StringComparer.OrdinalIgnoreCase);

        var movieIds = context.Movie.ToList()
            .Where(m => m.Title != null)
            .GroupBy(m => m.Title!.Trim(), StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.Min(m => m.Id), StringComparer.OrdinalIgnoreCase);

        var desired = new Dictionary<(int UserId, int MovieId), int>();
        foreach (var r in SeedRatings)
        {
            if (userIds.TryGetValue(r.User, out var uid) && movieIds.TryGetValue(r.Movie, out var mid))
            {
                desired[(uid, mid)] = r.Stars;
            }
        }

        var seedUserIdList = userIds.Values.ToList();
        var existing = context.UserRating
            .Where(r => seedUserIdList.Contains(r.UserId))
            .ToList();

        foreach (var rating in existing)
        {
            var key = (rating.UserId, rating.MovieId);
            if (desired.TryGetValue(key, out var stars))
            {
                rating.Stars = stars;   // fix stale value from an older seed
                desired.Remove(key);    // already present, so don't add again
            }
            else
            {
                context.UserRating.Remove(rating); // leftover from an older seed (or a duplicate)
            }
        }

        foreach (var (key, stars) in desired)
        {
            context.UserRating.Add(new UserRating
            {
                UserId = key.UserId,
                MovieId = key.MovieId,
                Stars = stars
            });
        }

        context.SaveChanges();
    }
}