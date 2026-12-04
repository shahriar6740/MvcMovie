namespace MvcMovie.Models;

public class RecommendationResult
{
    public int UserId { get; set; }

    public string UserName { get; set; } = string.Empty;

    public string FavoriteGenre { get; set; } = string.Empty;

    public List<Recommendation> Movies { get; set; } = new();
}
