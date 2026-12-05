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
            // Look for any movies.
            if (!context.Movie.Any())
            {
                context.Movie.AddRange(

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
                }
            );
            }

            if (!context.AppUser.Any())
            {
                context.AppUser.AddRange(
                    new AppUser { Name = "Ron" },
                    new AppUser { Name = "Mark" },
                    new AppUser { Name = "Steve" }
                );
            }

            if (!context.Movie.Any(m => m.Title == "Groundhog Day"))
            {
                context.Movie.Add(new Movie
                {
                    Title = "Groundhog Day",
                    ReleaseDate = DateTime.Parse("1993-2-12"),
                    Genre = "Comedy",
                    Price = 7.99M,
                    Rating = "PG"
                });
            }

            if (!context.Movie.Any(m => m.Title == "School of Rock"))
            {
                context.Movie.Add(new Movie
                {
                    Title = "School of Rock",
                    ReleaseDate = DateTime.Parse("2003-10-3"),
                    Genre = "Comedy",
                    Price = 8.99M,
                    Rating = "PG"
                });
            }

            context.SaveChanges();

            if (!context.UserRating.Any())
            {
                var ron = context.AppUser.Single(u => u.Name == "Ron");
                var mark = context.AppUser.Single(u => u.Name == "Mark");
                var steve = context.AppUser.Single(u => u.Name == "Steve");

                var ghostbusters = context.Movie.First(m => m.Title == "Ghostbusters ");
                var ghostbusters2 = context.Movie.First(m => m.Title == "Ghostbusters 2");
                var groundhogDay = context.Movie.First(m => m.Title == "Groundhog Day");
                var schoolOfRock = context.Movie.First(m => m.Title == "School of Rock");

                context.UserRating.AddRange(
                    new UserRating { UserId = ron.Id, MovieId = ghostbusters.Id, Stars = 5 },
                    new UserRating { UserId = ron.Id, MovieId = ghostbusters2.Id, Stars = 4 },
                    new UserRating { UserId = mark.Id, MovieId = groundhogDay.Id, Stars = 5 },
                    new UserRating { UserId = mark.Id, MovieId = schoolOfRock.Id, Stars = 4 },
                    new UserRating { UserId = steve.Id, MovieId = ghostbusters.Id, Stars = 4 },
                    new UserRating { UserId = steve.Id, MovieId = schoolOfRock.Id, Stars = 5 }
                );

                context.SaveChanges();
            }
        }
    }
}
