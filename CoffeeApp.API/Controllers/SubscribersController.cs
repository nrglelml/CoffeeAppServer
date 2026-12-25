using CoffeeApp.API.Context;
using CoffeeApp.API.DTOs.ReservationDtos;
using CoffeeApp.API.DTOs.SubscriberDtos;
using CoffeeApp.API.Entities;
using CoffeeApp.API.Entities.Enums;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CoffeeApp.API.Controllers
{
    public class SubscribersController(AppDbContext _context) : BaseAdminController
    {

        [HttpGet]
        public async Task<IActionResult> GetSubscriber()
        {
            var items = await _context.Subscribers
                .OrderByDescending(x => x.CreatedAt)
                .ProjectToType<ResultSubscriberDto>()
                .ToListAsync();
            return Ok(items);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var item = await _context.Subscribers.FindAsync(id);
            if (item == null)
            {
                return NotFound();
            }
            return Ok(item.Adapt<ResultSubscriberDto>());
        }
        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> CreateSubscriber(CreateSubscriberDto dto)
        {
            if (await _context.Subscribers.AnyAsync(x => x.Email == dto.Email))
                return Conflict("Bu e-posta zaten kayıtlı.");

            var item = dto.Adapt<Subscriber>();
            item.CreatedAt = DateTime.Now;

            await _context.Subscribers.AddAsync(item);
            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSubscriber(int id)
        {
            var item = await _context.Subscribers.FindAsync(id);
            if (item == null)
            {
                return NotFound();
            }
            _context.Subscribers.Remove(item);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
