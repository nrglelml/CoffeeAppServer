using CoffeeApp.API.Context;
using CoffeeApp.API.DTOs.OfferDtos;
using CoffeeApp.API.DTOs.WorkingHourDtos;
using CoffeeApp.API.Entities;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CoffeeApp.API.Controllers
{
 
    public class OffersController(AppDbContext _context) : BaseAdminController
    {

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> GetOffer()
        {
            var items = await _context.Offers
                .ProjectToType<ResultOfferDto>()
                .ToListAsync();
            return Ok(items);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var item = await _context.Offers.FindAsync(id);
            if (item == null)
            {
                return NotFound();
            }
            return Ok(item.Adapt<ResultOfferDto>());
        }

        [HttpPost]
        public async Task<IActionResult> CreateOffer(CreateOfferDto dto)
        {
            await _context.Offers.AddAsync(dto.Adapt<Offer>());
            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpPut]
        public async Task<IActionResult> UpdateOffer(UpdateOfferDto dto)
        {
            var item = await _context.Offers.FindAsync(dto.Id);
            if (item == null)
            {
                return NotFound();
            }
            dto.Adapt(item);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOffer(int id)
        {
            var item = await _context.Offers.FindAsync(id);
            if (item == null)
            {
                return NotFound();
            }
            _context.Offers.Remove(item);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
