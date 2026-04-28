using System.ComponentModel.DataAnnotations;

namespace InMemoryProductApi.DTOs
{
    public class CreateProductDto
    {
        [Required(ErrorMessage = "Product name is required")]
        [StringLength(100)]
        public string Name { get; set; }

        [Range(1, 100000)]
        public decimal Price { get; set; }
    }
}