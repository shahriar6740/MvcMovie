using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MvcMovie.Data;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MvcMovie.Models;

public static class SeedData
{
    public static void Initialize(IServiceProvider serviceProvider)
    {
        using var context = new MvcMovieContext(
            serviceProvider.GetRequiredService<
                DbContextOptions<MvcMovieContext>>());

        // 1. Seed additional movies without duplicating existing titles.
        var existingMovieTitles = context.Movie
            .Select(movie => movie.Title)
            .ToHashSet();

        var moviesToAdd = new List<Movie>();
        if (!existingMovieTitles.Contains("When Harry Met Sally"))
        {
            moviesToAdd.Add(new Movie
            {
                Title = "When Harry Met Sally",
                ReleaseDate = DateTime.Parse("1989-2-12"),
                Genre = "Romantic Comedy",
                Price = 7.99M,
                Rating = "PG"
            });
        }
        if (!existingMovieTitles.Contains("Ghostbusters "))
        {
            moviesToAdd.Add(new Movie
            {
                Title = "Ghostbusters ",
                ReleaseDate = DateTime.Parse("1984-3-13"),
                Genre = "Comedy",
                Price = 8.99M,
                Rating = "PG"
            });
        }
        if (!existingMovieTitles.Contains("Ghostbusters 2"))
        {
            moviesToAdd.Add(new Movie
            {
                Title = "Ghostbusters 2",
                ReleaseDate = DateTime.Parse("1986-2-23"),
                Genre = "Comedy",
                Price = 9.99M,
                Rating = "PG"
            });
        }
        if (!existingMovieTitles.Contains("Rio Bravo"))
        {
            moviesToAdd.Add(new Movie
            {
                Title = "Rio Bravo",
                ReleaseDate = DateTime.Parse("1959-4-15"),
                Genre = "Western",
                Price = 3.99M,
                Rating = "PG"
            });
        }
        if (!existingMovieTitles.Contains("The Martian"))
        {
            moviesToAdd.Add(new Movie
            {
                Title = "The Martian",
                ReleaseDate = DateTime.Parse("2015-10-2"),
                Genre = "Sci-Fi",
                Price = 9.99M,
                Rating = "PG-13"
            });
        }
        if (!existingMovieTitles.Contains("Interstellar"))
        {
            moviesToAdd.Add(new Movie
            {
                Title = "Interstellar",
                ReleaseDate = DateTime.Parse("2014-11-7"),
                Genre = "Sci-Fi",
                Price = 10.99M,
                Rating = "PG-13"
            });
        }
        if (!existingMovieTitles.Contains("Knives Out"))
        {
            moviesToAdd.Add(new Movie
            {
                Title = "Knives Out",
                ReleaseDate = DateTime.Parse("2019-11-27"),
                Genre = "Mystery",
                Price = 8.99M,
                Rating = "PG-13"
            });
        }

if (!existingMovieTitles.Contains("The Matrix"))
{
    moviesToAdd.Add(new Movie
    {
        Title = "The Matrix",
        ReleaseDate = DateTime.Parse("1999-3-31"),
        Genre = "Sci-Fi",
        Price = 9.99M,
        Rating = "R"
    });
}

if (!existingMovieTitles.Contains("Arrival"))
{
    moviesToAdd.Add(new Movie
    {
        Title = "Arrival",
        ReleaseDate = DateTime.Parse("2016-11-11"),
        Genre = "Sci-Fi",
        Price = 9.99M,
        Rating = "PG-13"
    });
}

if (!existingMovieTitles.Contains("Groundhog Day"))
{
    moviesToAdd.Add(new Movie
    {
        Title = "Groundhog Day",
        ReleaseDate = DateTime.Parse("1993-2-12"),
        Genre = "Comedy",
        Price = 7.99M,
        Rating = "PG"
    });
}

if (!existingMovieTitles.Contains("The Mask"))
{
    moviesToAdd.Add(new Movie
    {
        Title = "The Mask",
        ReleaseDate = DateTime.Parse("1994-7-29"),
        Genre = "Comedy",
        Price = 8.99M,
        Rating = "PG-13"
    });
}

        if (moviesToAdd.Count > 0)
        {
            context.Movie.AddRange(moviesToAdd);
            context.SaveChanges();
        }

        // 2. Seed 3 users without duplicating existing names.
        var existingUserNames = context.AppUser
            .Select(user => user.Name)
            .ToHashSet();

        var usersToAdd = new List<AppUser>();
        foreach (var name in new[] { "Alex", "Jordan", "Taylor" })
        {
            if (!existingUserNames.Contains(name))
            {
                usersToAdd.Add(new AppUser { Name = name });
            }
        }

        if (usersToAdd.Count > 0)
        {
            context.AppUser.AddRange(usersToAdd);
            context.SaveChanges();
        }

        // 3. Seed ratings using actual DB IDs so every user has unrated movies to recommend.
        var usersByName = context.AppUser.ToDictionary(user => user.Name, user => user.Id);
        var moviesByTitle = context.Movie.ToDictionary(movie => movie.Title, movie => movie.Id);

        var existingPairs = context.UserRating
            .Select(rating => new { rating.UserId, rating.MovieId })
            .ToHashSet();

        var desiredRatings = new[]
        {
            (User: "Alex", Movie: "The Martian", Stars: 5),
            (User: "Alex", Movie: "Interstellar", Stars: 5),
            (User: "Alex", Movie: "Knives Out", Stars: 4),
            (User: "Jordan", Movie: "The Martian", Stars: 5),
            (User: "Jordan", Movie: "Ghostbusters ", Stars: 4),
            (User: "Jordan", Movie: "Rio Bravo", Stars: 2),
            (User: "Taylor", Movie: "Interstellar", Stars: 4),
            (User: "Taylor", Movie: "When Harry Met Sally", Stars: 5),
            (User: "Taylor", Movie: "Ghostbusters 2", Stars: 3)
        };

        var ratingsToAdd = new List<UserRating>();
        foreach (var item in desiredRatings)
        {
            if (!usersByName.TryGetValue(item.User, out var userId))
            {
                continue;
            }
            if (!moviesByTitle.TryGetValue(item.Movie, out var movieId))
            {
                continue;
            }
            if (existingPairs.Contains(new { UserId = userId, MovieId = movieId }))
            {
                continue;
            }

            ratingsToAdd.Add(new UserRating
            {
                UserId = userId,
                MovieId = movieId,
                Stars = item.Stars
            });
        }

        if (ratingsToAdd.Count > 0)
        {
            context.UserRating.AddRange(ratingsToAdd);
            context.SaveChanges();
        }
    }
}