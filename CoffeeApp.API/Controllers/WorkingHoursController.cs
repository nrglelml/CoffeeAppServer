using CoffeeApp.API.Context;
using CoffeeApp.API.DTOs.WorkingHourDtos;
using CoffeeApp.API.Entities;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CoffeeApp.API.Controllers
{
    public class WorkingHoursController(AppDbContext _context) : BaseAdminController
    {

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> GetWorkingHour()
        {
            var items = await _context.WorkingHours
                .ProjectToType<ResultWorkingHourDto>()
                .ToListAsync();
            return Ok(items);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var item = await _context.WorkingHours.FindAsync(id);
            if (item == null)
            {
                return NotFound();
            }
            return Ok(item.Adapt<ResultWorkingHourDto>());
        }

        [HttpPost]
        public async Task<IActionResult> CreateWorkingHour(CreateWorkingHourDto dto)
        {
            await _context.WorkingHours.AddAsync(dto.Adapt<WorkingHour>());
            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpPut]
        public async Task<IActionResult> UpdateWorkingHour(UpdateWorkingHourDto dto)
        {
            var item = await _context.WorkingHours.FindAsync(dto.Id);
            if (item == null)
            {
                return NotFound();
            }
            dto.Adapt(item);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteWorkingHour(int id)
        {
            var item = await _context.WorkingHours.FindAsync(id);
            if (item == null)
            {
                return NotFound();
            }
            _context.WorkingHours.Remove(item);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
