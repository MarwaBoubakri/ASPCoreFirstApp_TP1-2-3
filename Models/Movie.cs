using System.ComponentModel.DataAnnotations;
namespace ASPCoreFirstApp.Models
{
    public class Movie
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
         public string Name { get; set; } = "";

        public int GenreId { get; set; }

        public Genre? Genre { get; set; }
        
        [ConcurrencyCheck]
        public bool IsAvailable { get; set; } = true;
    }
}