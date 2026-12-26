using System.ComponentModel.DataAnnotations;

namespace WebApiNetCore5.Models
{
    public class Movie
    {
        public int Id { get; set; }

        [Required]
        [StringLength(255)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(255)]
        public string Genre { get; set; } = string.Empty;

        [Required]
        [StringLength(255)]
        public string Duration { get; set; } = string.Empty;

        // La colonna e' SMALLDATETIME: accetta solo date in questo intervallo
        [Range(typeof(DateTime), "1900-01-01", "2079-06-06", ParseLimitsInInvariantCulture = true)]
        public DateTime ReleaseDate { get; set; }
    }
}
