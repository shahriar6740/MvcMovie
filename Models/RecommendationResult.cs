namespace MvcMovie.Models;

public class RecommendationResult
{
    public int UserId { get; set; }
    public string UserName { get; set; } = "";
    public string FavoriteGenre { get; set; } = "";
    public List<RecommendedMovie> Movies { get; set; } = new();
}

public class RecommendedMovie
{
    public string Title { get; set; } = "";
    public double AverageStars { get; set; }
}