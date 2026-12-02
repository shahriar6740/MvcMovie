using System.Collections.Generic;

namespace MvcMovie.Models;

// One recommended movie, with its average star rating across all users.
public class MovieRecommendation
{
    public string Title { get; set; } = string.Empty;
    public double AverageStars { get; set; }
}

// Everything the Recommend view (and the API) needs to display for one user.
public class RecommendationViewModel
{
    public int UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string? FavoriteGenre { get; set; }
    public List<MovieRecommendation> Recommendations { get; set; } = new();
}
