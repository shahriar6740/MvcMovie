using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MvcMovie.Data;
using System;
using System.Linq;

namespace MvcMovie.Models;

public static class SeedData
{
    public static void Initialize(IServiceProvider serviceProvider)
    {
        using (var context = new MvcMovieContext(
            serviceProvider.GetRequiredService<
                DbContextOptions<MvcMovieContext>>()))
        {
            var movies = new[]
            {
                new Movie
                {
                    Title = "When Harry Met Sally",
                    ReleaseDate = DateTime.Parse("1989-2-12"),
                    Genre = "Romantic Comedy",
                    Price = 7.99M,
                    Rating = "PG"
                },
                new Movie
                {
                    Title = "Ghostbusters ",
                    ReleaseDate = DateTime.Parse("1984-3-13"),
                    Genre = "Comedy",
                    Price = 8.99M,
                    Rating = "PG"
                },
                new Movie
                {
                    Title = "Ghostbusters 2",
                    ReleaseDate = DateTime.Parse("1986-2-23"),
                    Genre = "Comedy",
                    Price = 9.99M,
                    Rating = "PG"
                },
                new Movie
                {
                    Title = "Rio Bravo",
                    ReleaseDate = DateTime.Parse("1959-4-15"),
                    Genre = "Western",
                    Price = 3.99M,
                    Rating = "PG"
                },
                new Movie
                {
                    Title = "Legally Blonde",
                    ReleaseDate = DateTime.Parse("2001-7-13"),
                    Genre = "Comedy",
                    Price = 8.99M,
                    Rating = "PG-13"
                },
                new Movie
                {
                    Title = "Dumb and Dumber",
                    ReleaseDate = DateTime.Parse("1994-12-16"),
                    Genre = "Comedy",
                    Price = 7.99M,
                    Rating = "PG-13"
                },
                new Movie
                {
                    Title = "Tombstone",
                    ReleaseDate = DateTime.Parse("1993-12-25"),
                    Genre = "Western",
                    Price = 9.99M,
                    Rating = "R"
                },
                new Movie
                {
                    Title = "The Godfather",
                    ReleaseDate = DateTime.Parse("1972-3-24"),
                    Genre = "Drama",
                    Price = 10.99M,
                    Rating = "R"
                },
                new Movie
                {
                    Title = "Goodfellas",
                    ReleaseDate = DateTime.Parse("1990-9-19"),
                    Genre = "Drama",
                    Price = 10.99M,
                    Rating = "R"
                },
                new Movie
                {
                    Title = "The Shawshank Redemption",
                    ReleaseDate = DateTime.Parse("1994-10-14"),
                    Genre = "Drama",
                    Price = 10.99M,
                    Rating = "R"
                },
                new Movie
                {
                    Title = "Pulp Fiction",
                    ReleaseDate = DateTime.Parse("1994-10-14"),
                    Genre = "Drama",
                    Price = 10.99M,
                    Rating = "R"
                },
                new Movie
                {
                    Title = "The Mask",
                    ReleaseDate = DateTime.Parse("1994-7-29"),
                    Genre = "Comedy",
                    Price = 8.99M,
                    Rating = "PG-13"
                },
                new Movie
                {
                    Title = "Airplane!",
                    ReleaseDate = DateTime.Parse("1980-7-2"),
                    Genre = "Comedy",
                    Price = 7.99M,
                    Rating = "PG"
                }
            };

            foreach (var movie in movies)
            {
                if (!context.Movie.Any(m => m.Title == movie.Title))
                {
                    context.Movie.Add(movie);
                }
            }
            context.SaveChanges();

            var names = new[] { "Alice", "Bob", "Carol" };
            foreach (var name in names)
            {
                if (!context.AppUser.Any(u => u.Name == name))
                {
                    context.AppUser.Add(new AppUser { Name = name });
                }
            }
            context.SaveChanges();

            AddRating(context, "Alice", "Ghostbusters ", 5);
            AddRating(context, "Alice", "Ghostbusters 2", 4);
            RemoveRating(context, "Alice", "Legally Blonde");
            RemoveRating(context, "Alice", "Dumb and Dumber");

            AddRating(context, "Bob", "Rio Bravo", 5);
            AddRating(context, "Bob", "Tombstone", 4);
            AddRating(context, "Bob", "Ghostbusters ", 3);
            AddRating(context, "Bob", "Legally Blonde", 4);
            AddRating(context, "Bob", "Dumb and Dumber", 5);
            AddRating(context, "Bob", "The Mask", 4);
            AddRating(context, "Bob", "The Shawshank Redemption", 5);
            AddRating(context, "Bob", "Pulp Fiction", 4);

            AddRating(context, "Carol", "The Godfather", 5);
            AddRating(context, "Carol", "Goodfellas", 4);
            AddRating(context, "Carol", "Rio Bravo", 3);

            context.SaveChanges();
        }
    }

    private static void AddRating(MvcMovieContext context, string userName, string movieTitle, int stars)
    {
        var user = context.AppUser.First(u => u.Name == userName);
        var movie = context.Movie.First(m => m.Title == movieTitle);

        if (!context.UserRating.Any(r => r.UserId == user.Id && r.MovieId == movie.Id))
        {
            context.UserRating.Add(new UserRating
            {
                UserId = user.Id,
                MovieId = movie.Id,
                Stars = stars
            });
        }
    }

    private static void RemoveRating(MvcMovieContext context, string userName, string movieTitle)
    {
        var user = context.AppUser.First(u => u.Name == userName);
        var movie = context.Movie.First(m => m.Title == movieTitle);
        var rating = context.UserRating.FirstOrDefault(r => r.UserId == user.Id && r.MovieId == movie.Id);

        if (rating != null)
        {
            context.UserRating.Remove(rating);
        }
    }
}