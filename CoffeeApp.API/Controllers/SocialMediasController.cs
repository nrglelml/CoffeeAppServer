using CoffeeApp.API.Context;
using CoffeeApp.API.DTOs.SocialMediaDtos;
using CoffeeApp.API.Entities;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CoffeeApp.API.Controllers
{

    public class SocialMediasController(AppDbContext _context) : BaseAdminController
    {

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> GetSocialMedia()
        {
            var items = await _context.SocialMedias
                .ProjectToType<ResultSocialMediaDto>()
                .ToListAsync();
            return Ok(items);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var item = await _context.SocialMedias.FindAsync(id);
            if (item == null)
            {
                return NotFound();
            }
            return Ok(item.Adapt<ResultSocialMediaDto>());
        }

        [HttpPost]
        public async Task<IActionResult> CreateSocialMedia(CreateSocialMediaDto dto)
        {
            await _context.SocialMedias.AddAsync(dto.Adapt<SocialMedia>());
            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpPut]
        public async Task<IActionResult> UpdateSocialMedia(UpdateSocialMediaDto dto)
        {
            var item = await _context.SocialMedias.FindAsync(dto.Id);
            if (item == null)
            {
                return NotFound();
            }
            dto.Adapt(item);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSocialMedia(int id)
        {
            var item = await _context.SocialMedias.FindAsync(id);
            if (item == null)
            {
                return NotFound();
            }
            _context.SocialMedias.Remove(item);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
