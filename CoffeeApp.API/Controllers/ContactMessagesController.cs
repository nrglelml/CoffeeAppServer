using CoffeeApp.API.Context;
using CoffeeApp.API.DTOs.ContactMessagesDtos;
using CoffeeApp.API.Entities;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CoffeeApp.API.Controllers
{
    public class ContactMessagesController(AppDbContext _context) : BaseAdminController
    {

        [HttpGet]
        public async Task<IActionResult> GetMessages()
        {
            var items = await _context.ContactMessages
                .OrderByDescending(x => x.CreatedAt)
                .ProjectToType<ResultContactMessagesDto>()
                .ToListAsync();
            return Ok(items);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var item = await _context.ContactMessages.FindAsync(id);
            if (item == null)
            {
                return NotFound();
            }
            return Ok(item.Adapt<ResultContactMessagesDto>());
        }
        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> CreateMessage(CreateContactMessagesDto dto)
        {
            var message = dto.Adapt<ContactMessage>();
            message.IsRead = false;
            message.CreatedAt = DateTime.Now;

            await _context.ContactMessages.AddAsync(message);
            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpPut]
        public async Task<IActionResult> UpdateMessage(UpdateContactMessagesDto dto)
        {
            var item = await _context.ContactMessages.FindAsync(dto.Id);
            if (item == null)
            {
                return NotFound();
            }
            item.IsRead = dto.IsRead;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMessage(int id)
        {
            var item = await _context.ContactMessages.FindAsync(id);
            if (item == null)
            {
                return NotFound();
            }
            _context.ContactMessages.Remove(item);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
