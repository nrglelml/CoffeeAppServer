using CoffeeApp.API.Context;
using CoffeeApp.API.DTOs.BannerDtos;
using CoffeeApp.API.DTOs.CategoryDtos;
using CoffeeApp.API.Entities;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CoffeeApp.API.Controllers
{

    public class BannersController(AppDbContext _context) : BaseAdminController
    {
        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> GetBanners()
        {
            var banners = await _context.Banners
                .ProjectToType<ResultBannerDto>()
                .ToListAsync();
            return Ok(banners);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var banner = await _context.Banners.FindAsync(id);
            if (banner == null)
            {
                return NotFound();
            }
            return Ok(banner.Adapt<ResultBannerDto>());
        }

        [HttpPost]
        public async Task<IActionResult> CreateBanner(CreateBannerDto dto)
        {
            await _context.Banners.AddAsync(dto.Adapt<Banner>());
            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpPut]
        public async Task<IActionResult> UpdateBanner(UpdateBannerDto dto)
        {
            var banner = await _context.Banners.FindAsync(dto.Id);
            if (banner == null)
            {
                return NotFound();
            }
            dto.Adapt(banner);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBanner(int id)
        {
            var banner = await _context.Banners.FindAsync(id);
            if (banner == null)
            {
                return NotFound();
            }
            _context.Banners.Remove(banner);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
