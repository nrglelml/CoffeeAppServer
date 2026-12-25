using CoffeeApp.API.Context;
using CoffeeApp.API.DTOs.ContactInfoDtos;
using CoffeeApp.API.Entities;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CoffeeApp.API.Controllers
{
    public class ContactInfosController(AppDbContext _context) : BaseAdminController
    {
        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> GetContactInfos()
        {
            var items = await _context.ContactInfos
                .ProjectToType<ResultContactInfoDto>()
                .ToListAsync();
            return Ok(items);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var item = await _context.ContactInfos.FindAsync(id);
            if (item == null)
            {
                return NotFound();
            }
            return Ok(item.Adapt<ResultContactInfoDto>());
        }

        [HttpPost]
        public async Task<IActionResult> CreateContactInfo(CreateContactInfoDto dto)
        {
            await _context.ContactInfos.AddAsync(dto.Adapt<ContactInfo>());
            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpPut]
        public async Task<IActionResult> UpdateContactInfo(UpdateContactInfoDto dto)
        {
            var item = await _context.ContactInfos.FindAsync(dto.Id);
            if (item == null)
            {
                return NotFound();
            }
            dto.Adapt(item);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteContactInfo(int id)
        {
            var item = await _context.ContactInfos.FindAsync(id);
            if (item == null)
            {
                return NotFound();
            }
            _context.ContactInfos.Remove(item);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}