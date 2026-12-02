
using System.ComponentModel.DataAnnotations;

namespace ASPCoreFirstApp.ViewModels
{
    public class AddReviewViewModel
    {
        public int MovieId { get; set; }

        [Range(1, 5)]
        public int Rating { get; set; }

        [Required]
        public string Comment { get; set; } = "";

    }
}
