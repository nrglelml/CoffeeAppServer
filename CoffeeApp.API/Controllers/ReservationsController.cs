using CoffeeApp.API.Context;
using CoffeeApp.API.DTOs.ReservationDtos;
using CoffeeApp.API.Entities;
using CoffeeApp.API.Entities.Enums;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CoffeeApp.API.Controllers
{

    public class ReservationsController(AppDbContext _context) : BaseAdminController
    {
              
        [HttpGet]
        public async Task<IActionResult> GetReservation()
        {
            var items = await _context.Reservations
                .OrderByDescending(x => x.CreatedAt)
                .ProjectToType<ResultReservationDto>()
                .ToListAsync();
            return Ok(items);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var item = await _context.Reservations.FindAsync(id);
            if (item == null)
            {
                return NotFound();
            }
            return Ok(item.Adapt< ResultReservationDto > ());
        }
        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> CreateReservation(CreateReservationDto dto)
        {
            var reservation = dto.Adapt<Reservation>();
            reservation.Status = ReservationStatus.Pending;
            reservation.CreatedAt = DateTime.Now;

            await _context.Reservations.AddAsync(reservation);
            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpPut]
        public async Task<IActionResult> UpdateReservation(UpdateReservationDto dto)
        {
            var item = await _context.Reservations.FindAsync(dto.Id);
            if (item == null)
            {
                return NotFound();
            }
            dto.Adapt(item);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteReservation(int id)
        {
            var item = await _context.Reservations.FindAsync(id);
            if (item == null)
            {
                return NotFound();
            }
            _context.Reservations.Remove(item);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
