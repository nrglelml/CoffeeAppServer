using CoffeeApp.API.Context;
using CoffeeApp.API.DTOs.ServiceDtos;
using CoffeeApp.API.Entities;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CoffeeApp.API.Controllers
{

    public class ServicesController(AppDbContext _context) : BaseAdminController
    {

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> GetServices()
        {
            var services = await _context.Services
                .ProjectToType<ResultServiceDto>()
                .ToListAsync();
            return Ok(services);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var service = await _context.Services.FindAsync(id);
            if (service == null)
            {
                return NotFound();
            }
            return Ok(service.Adapt<ResultServiceDto>());
        }

        [HttpPost]
        public async Task<IActionResult> CreateService(CreateServiceDto dto)
        {
            await _context.Services.AddAsync(dto.Adapt<Service>());
            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpPut]
        public async Task<IActionResult> UpdateService(UpdateServiceDto dto)
        {
            var service = await _context.Services.FindAsync(dto.Id);
            if (service == null)
            {
                return NotFound();
            }
            dto.Adapt(service);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteService(int id)
        {
            var service = await _context.Services.FindAsync(id);
            if (service == null)
            {
                return NotFound();
            }
            _context.Services.Remove(service);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
