using CoffeeApp.API.Context;
using CoffeeApp.API.DTOs.TestimonialDtos;
using CoffeeApp.API.Entities;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CoffeeApp.API.Controllers
{
    public class TestimonialsController(AppDbContext _context) : BaseAdminController
    {

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> GetTestimonials()
        {
            var testimonials = await _context.Testimonials
                .ProjectToType<ResultTestimonialDto>()
                .ToListAsync();
            return Ok(testimonials);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var testimonial = await _context.Testimonials.FindAsync(id);
            if (testimonial == null)
            {
                return NotFound();
            }
            return Ok(testimonial.Adapt<ResultTestimonialDto>());
        }

        [HttpPost]
        public async Task<IActionResult> CreateTestimonial(CreateTestimonialDto dto)
        {
            await _context.Testimonials.AddAsync(dto.Adapt<Testimonial>());
            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpPut]
        public async Task<IActionResult> UpdateTestimonial(UpdateTestimonialDto dto)
        {
            var testimonial = await _context.Testimonials.FindAsync(dto.Id);
            if (testimonial == null)
            {
                return NotFound();
            }
            dto.Adapt(testimonial);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTestimonial(int id)
        {
            var testimonial = await _context.Testimonials.FindAsync(id);
            if (testimonial == null)
            {
                return NotFound();
            }
            _context.Testimonials.Remove(testimonial);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
