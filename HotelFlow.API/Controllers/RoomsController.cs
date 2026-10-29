
using HotelFlow.API.Data;
using HotelFlow.API.Models;
using HotelFlow.API.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace HotelFlow.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class RoomsController : ControllerBase
{
    private readonly HotelFlowDbContext _context;

    public RoomsController(HotelFlowDbContext context)
    {
        _context = context;
    }

    // GET: api/Rooms
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Room>>> GetAll()
    {
        var rooms = await _context.Rooms
            .AsNoTracking()
            .OrderBy(room => room.RoomNumber)
            .ToListAsync();

        return Ok(rooms);
    }

    // GET: api/Rooms/1
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Room>> GetById(int id)
    {
        var room = await _context.Rooms
            .AsNoTracking()
            .FirstOrDefaultAsync(room => room.Id == id);

        if (room is null)
        {
            return NotFound(new
            {
                message = $"ID değeri {id} olan oda bulunamadı."
            });
        }

        return Ok(room);
    }

    // POST: api/Rooms
    [Authorize(Roles = "Admin,Reception")]
    [HttpPost]
    public async Task<ActionResult<Room>> Create(
        CreateRoomRequest request)
    {
        var roomNumberExists = await _context.Rooms
            .AnyAsync(room => room.RoomNumber == request.RoomNumber);

        if (roomNumberExists)
        {
            return Conflict(new
            {
                message = "Bu oda numarası zaten kayıtlı."
            });
        }

        var room = new Room
        {
            RoomNumber = request.RoomNumber.Trim(),
            RoomType = request.RoomType.Trim(),
            Floor = request.Floor,
            Status = RoomStatus.Available
        };

        _context.Rooms.Add(room);
        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetById),
            new { id = room.Id },
            room);
    }

    // PUT: api/Rooms/1
    // Oda bilgilerini günceller; durum ayrı endpoint'ten değiştirilir.
    [Authorize(Roles = "Admin,Reception")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        UpdateRoomRequest request)
    {
        var room = await _context.Rooms
            .FirstOrDefaultAsync(room => room.Id == id);

        if (room is null)
        {
            return NotFound(new
            {
                message = $"ID değeri {id} olan oda bulunamadı."
            });
        }

        var roomNumberExists = await _context.Rooms
            .AnyAsync(existingRoom =>
                existingRoom.Id != id &&
                existingRoom.RoomNumber == request.RoomNumber);

        if (roomNumberExists)
        {
            return Conflict(new
            {
                message = "Bu oda numarası başka bir odada kullanılıyor."
            });
        }

        room.RoomNumber = request.RoomNumber.Trim();
        room.RoomType = request.RoomType.Trim();
        room.Floor = request.Floor;

        await _context.SaveChangesAsync();

        return Ok(room);
    }

    // PATCH: api/Rooms/1/status
    // Yalnızca odanın durumunu günceller.
    [Authorize(Roles = "Admin,Housekeeping")]
    [HttpPatch("{id:int}/status")]
    public async Task<IActionResult> UpdateStatus(
        int id,
        UpdateRoomStatusRequest request)
    {
        if (!Enum.IsDefined(typeof(RoomStatus), request.Status))
        {
            return BadRequest(new
            {
                message = "Geçersiz oda durumu."
            });
        }

        var room = await _context.Rooms
            .FirstOrDefaultAsync(room => room.Id == id);

        if (room is null)
        {
            return NotFound(new
            {
                message = $"ID değeri {id} olan oda bulunamadı."
            });
        }

        room.Status = request.Status;

        await _context.SaveChangesAsync();

        return Ok(room);
    }

    // POST: api/Rooms/1/cleaning-complete
[Authorize(Roles = "Admin,Housekeeping")]
[HttpPost("{id:int}/cleaning-complete")]
public async Task<IActionResult> CompleteCleaning(int id)
{
    var room = await _context.Rooms
        .FirstOrDefaultAsync(room => room.Id == id);

    if (room is null)
    {
        return NotFound(new
        {
            message = "Oda bulunamadı."
        });
    }

    if (room.Status != RoomStatus.Cleaning)
    {
        return Conflict(new
        {
            message = "Yalnızca temizlik bekleyen odalar müsait hâle getirilebilir."
        });
    }

    var hasCheckedInGuest = await _context.Reservations
        .AnyAsync(reservation =>
            reservation.RoomId == id &&
            reservation.Status == ReservationStatus.CheckedIn);

    if (hasCheckedInGuest)
    {
        return Conflict(new
        {
            message = "Odada konaklayan bir misafir bulunduğu için işlem yapılamaz."
        });
    }

    room.Status = RoomStatus.Available;

    await _context.SaveChangesAsync();

    return Ok(new
    {
        message = "Oda temizlendi ve müsait duruma getirildi.",
        room.Id,
        room.RoomNumber,
        status = room.Status.ToString()
    });
}
}
