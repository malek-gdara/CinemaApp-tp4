using System.ComponentModel.DataAnnotations;

namespace AspCoreFirstApp.Models
{
    public class Genre
    {
        public Guid Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        // Propriété de navigation (côté "1" de la relation 1-N)
        public ICollection<Movie> Movies { get; set; } = new List<Movie>();
    }
}