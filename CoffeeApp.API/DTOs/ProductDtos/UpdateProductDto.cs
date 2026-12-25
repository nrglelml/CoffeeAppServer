using CoffeeApp.API.Entities;

namespace CoffeeApp.API.DTOs.ProductDtos
{
    public class UpdateProductDto:CreateProductDto
    {
        public int Id { get; set; }
      
    }
}
