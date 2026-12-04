namespace MvcMovie.Models;

public class Recommendation
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public double AverageStars { get; set; }
}
