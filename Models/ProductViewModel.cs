using Microsoft.AspNetCore.Http.HttpResults;
using System.ComponentModel.DataAnnotations;

namespace ProductsApp.Models
{
    public class ProductViewModel
    {
        public string? Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0.")]
        public decimal Price { get; set; }

        [Display(Name = "Price")]
        public string? FormattedPrice { get; set; }

        [Required]
        public string? Description { get; set; }

        [DataType(DataType.Date)]
        public DateTime CreatedAt { get; set; }


        [Display(Name = "Created At")]
        public string? FormattedDateTime { get; set; }

        public string? ImageUrl { get; set; }

        [Display(Name = "Upload Image")]
        public IFormFile? ImageFile { get; set; }

        public decimal EstimatedTax { get; set; }

        [Display(Name = "Tax")]
        public string? FormattedEstimatedTax { get; set; }

    }
}
