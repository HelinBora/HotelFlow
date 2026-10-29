
using HotelFlow.API.Data;
using HotelFlow.API.DTOs;
using HotelFlow.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace HotelFlow.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class GuestsController : ControllerBase
{
    private readonly HotelFlowDbContext _context;

    public GuestsController(HotelFlowDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Guest>>> GetAll()
    {
        var guests = await _context.Guests
            .AsNoTracking()
            .OrderBy(guest => guest.FullName)
            .ToListAsync();

        return Ok(guests);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Guest>> GetById(int id)
    {
        var guest = await _context.Guests
            .AsNoTracking()
            .FirstOrDefaultAsync(guest => guest.Id == id);

        if (guest is null)
        {
            return NotFound(new
            {
                message = "Misafir bulunamadı."
            });
        }

        return Ok(guest);
    }

    [Authorize(Roles = "Admin,Reception")]
    [HttpPost]
    public async Task<ActionResult<Guest>> Create(CreateGuestRequest request)
    {
        var guest = new Guest
        {
            FullName = request.FullName.Trim(),
            Email = string.IsNullOrWhiteSpace(request.Email)
                ? null
                : request.Email.Trim(),
            Phone = string.IsNullOrWhiteSpace(request.Phone)
                ? null
                : request.Phone.Trim()
        };

        _context.Guests.Add(guest);

        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetById),
            new { id = guest.Id },
            guest);
    }
}
