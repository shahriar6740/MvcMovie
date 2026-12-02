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
            if (!context.Movie.Any(m => m.Title == "When Harry Met Sally"))
            {
            context.Movie.Add(
                 new Movie
                {
                    Title = "When Harry Met Sally",
                    ReleaseDate = DateTime.Parse("1989-2-12"),
                    Genre = "Romantic Comedy",
                    Price = 7.99M,
                    Rating = "PG"
                }
            );                
            }
            if (!context.Movie.Any(m => m.Title == "Ghostbusters "))
            {
                context.Movie.Add(
                    new Movie
                    {
                        Title = "Ghostbusters ",
                        ReleaseDate = DateTime.Parse("1984-3-13"),
                        Genre = "Comedy",
                        Price = 8.99M,
                        Rating = "PG"
                    }
                );
            }
            if (!context.Movie.Any(m => m.Title == "Ghostbusters 2"))
            {
                context.Movie.Add(
                    new Movie
                    {
                        Title = "Ghostbusters 2",
                        ReleaseDate = DateTime.Parse("1986-2-23"),
                        Genre = "Comedy",
                        Price = 9.99M,
                        Rating = "PG"
                    }
                );
            }
            if (!context.Movie.Any(m => m.Title == "Rio Bravo"))
            {
                context.Movie.Add(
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
            if (!context.Movie.Any(m => m.Title == "The Matrix"))
            {
                context.Movie.Add(
                    new Movie
                    {
                        Title = "The Matrix",
                        ReleaseDate = DateTime.Parse("1999-3-31"),
                        Genre = "Science Fiction",
                        Price = 6.99M,
                        Rating = "R"
                    }
                );
            }
            if (!context.Movie.Any(m => m.Title == "Inception"))
            {
                context.Movie.Add(
                    new Movie
                    {
                        Title = "Inception",
                        ReleaseDate = DateTime.Parse("2010-7-16"),
                        Genre = "Science Fiction",
                        Price = 10.99M,
                        Rating = "PG-13"
                    }
                );
            }
            if (!context.Movie.Any(m => m.Title == "Interstellar"))
            {
                context.Movie.Add(
                    new Movie
                    {
                        Title = "Interstellar",
                        ReleaseDate = DateTime.Parse("2014-11-7"),
                        Genre = "Science Fiction",
                        Price = 12.99M,
                        Rating = "PG-13"    
                    }
                );
            }
            if (!context.Movie.Any(m => m.Title == "Spaceballs"))
            {
                context.Movie.Add(
                    new Movie
                    {
                        Title = "Spaceballs",
                        ReleaseDate = DateTime.Parse("1987-6-24"),
                        Genre = "Comedy",
                        Price = 5.99M,
                        Rating = "PG"
                    }
                );
            }

            if (!context.AppUsers.Any(m => m.Name == "Ryan Spencer"))
            {
                context.AppUsers.Add(
                    new AppUser
                    {
                        Name = "Ryan Spencer",
                    }
                );
            }
            if (!context.AppUsers.Any(m => m.Name == "Steven Spencer"))
            {
                context.AppUsers.Add(
                    new AppUser
                    {
                        Name = "Steven Spencer",
                    }
                );
            }
            if (!context.AppUsers.Any(m => m.Name == "John Smith"))
            {
                context.AppUsers.Add(
                    new AppUser
                    {
                        Name = "John Smith",
                    }
                );
            }


            if (!context.UserRating.Any(m => m.UserId == 1 && m.MovieId == 8))
            {
                context.UserRating.Add(
                    new UserRating
                    {
                        UserId = 1,
                        MovieId = 8,
                        Stars = 5
                    }
                );
            }
            if (!context.UserRating.Any(m => m.UserId == 2 && m.MovieId == 6))
            {
                context.UserRating.Add(
                    new UserRating
                    {
                        UserId = 2,
                        MovieId = 6,
                        Stars = 4
                    }
                );
            }
            if (!context.UserRating.Any(m => m.UserId == 3 && m.MovieId == 7))
            {
                context.UserRating.Add(
                    new UserRating
                    {
                        UserId = 3,
                        MovieId = 7,
                        Stars = 2
                    }
                );
            }
            context.SaveChanges();
        }

    }
}