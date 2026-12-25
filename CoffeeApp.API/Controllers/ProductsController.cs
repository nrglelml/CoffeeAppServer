using CoffeeApp.API.Context;
using CoffeeApp.API.DTOs.ProductDtos;
using CoffeeApp.API.Entities;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CoffeeApp.API.Controllers
{
    public class ProductsController(AppDbContext _context) : BaseAdminController
    {

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> GetProduct()
        {
            var items = await _context.Products
         .ProjectToType<ResultProductDto>()
         .ToListAsync();
            return Ok(items);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var item = await _context.Products
                .Where(x => x.Id == id)
                .ProjectToType<ResultProductDto>()
                .FirstOrDefaultAsync();

            if (item == null)
            {
                return NotFound();
            }
            return Ok(item);
        }

        [HttpPost]
        public async Task<IActionResult> CreateProduct(CreateProductDto dto)
        {
            if (!await _context.Categories.AnyAsync(x => x.Id == dto.CategoryId))
                return BadRequest("Seçilen kategori bulunamadı.");
            await _context.Products.AddAsync(dto.Adapt<Product>());
            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpPut]
        public async Task<IActionResult> UpdateProduct(UpdateProductDto dto)
        {
            var item = await _context.Products.FindAsync(dto.Id);
            if (item == null)
            {
                return NotFound();
            }
            if (!await _context.Categories.AnyAsync(x => x.Id == dto.CategoryId))
                return BadRequest("Seçilen kategori bulunamadı.");
            dto.Adapt(item);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var item = await _context.Products.FindAsync(id);
            if (item == null)
            {
                return NotFound();
            }
            _context.Products.Remove(item);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
