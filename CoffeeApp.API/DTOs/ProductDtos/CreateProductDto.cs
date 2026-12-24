using System.ComponentModel.DataAnnotations;

namespace CoffeeApp.API.DTOs.ProductDtos
{
    public class CreateProductDto
    {
        [Required(ErrorMessage = "Ürün adı zorunludur.")]
        [StringLength(100, ErrorMessage = "Ürün adı en fazla 100 karakter olabilir.")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Açıklama zorunludur.")]
        [StringLength(500, ErrorMessage = "Açıklama en fazla 500 karakter olabilir.")]
        public string Description { get; set; }

        [Range(0.01, 100000, ErrorMessage = "Fiyat 0'dan büyük, en fazla 100000 olmalı.")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Görsel zorunludur.")]
        public string ImageUrl { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Kategori seçin.")]
        public int CategoryId { get; set; }
    }
}
