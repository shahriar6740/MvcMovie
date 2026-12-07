using System.ComponentModel.DataAnnotations;

namespace MvcMovie.Models
{
    public class AppUser
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;
    }
}