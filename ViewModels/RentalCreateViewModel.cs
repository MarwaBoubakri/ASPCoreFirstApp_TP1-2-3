using System.ComponentModel.DataAnnotations;

namespace ASPCoreFirstApp.ViewModels
{
    public class RentalCreateViewModel
    {
        public int MovieId { get; set; }

        public string MovieName { get; set; } = "";

        [Required]
        public int CustomerId { get; set; }

        public List<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem> Customers { get; set; } = new();
    }
}