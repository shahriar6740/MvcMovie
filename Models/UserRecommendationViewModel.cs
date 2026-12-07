using System.Collections.Generic;

namespace MvcMovie.Models;

public class RecommendedMovieItem
{
    public string Title { get; set; } = string.Empty;
    public string Genre { get; set; } = string.Empty;
    public double AverageStars { get; set; }
    public int RatingCount { get; set; }
}

public class UserRecommendationViewModel
{
    public int UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string FavoriteGenre { get; set; } = "None";
    public List<RecommendedMovieItem> Recommendations { get; set; } = new();
}