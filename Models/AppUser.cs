using System.ComponentModel.DataAnnotations;

namespace MvcMovie.Models;

public class AppUser
{
    public int Id { get; set; }

    [Required]
    [StringLength(60)]
    public string Name { get; set; } = string.Empty;

    public ICollection<UserRating> Ratings { get; set; } = new List<UserRating>();
}
