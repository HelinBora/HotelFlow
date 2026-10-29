
using HotelFlow.API.Data;
using HotelFlow.API.DTOs;
using HotelFlow.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HotelFlow.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReservationsController : ControllerBase
{
    private readonly HotelFlowDbContext _context;

    public ReservationsController(HotelFlowDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Reservation>>> GetAll()
    {
        var reservations = await _context.Reservations
            .AsNoTracking()
            .Include(reservation => reservation.Guest)
            .Include(reservation => reservation.Room)
            .OrderBy(reservation => reservation.CheckInDate)
            .ToListAsync();

        return Ok(reservations);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Reservation>> GetById(int id)
    {
        var reservation = await _context.Reservations
            .AsNoTracking()
            .Include(reservation => reservation.Guest)
            .Include(reservation => reservation.Room)
            .FirstOrDefaultAsync(reservation => reservation.Id == id);

        if (reservation is null)
        {
            return NotFound(new
            {
                message = "Rezervasyon bulunamadı."
            });
        }

        return Ok(reservation);
    }

    [HttpPost]
    public async Task<ActionResult<Reservation>> Create(
        CreateReservationRequest request)
    {
        if (request.GuestId <= 0 || request.RoomId <= 0)
        {
            return BadRequest(new
            {
                message = "Geçerli bir misafir ve oda seçilmelidir."
            });
        }

        if (request.CheckInDate >= request.CheckOutDate)
        {
            return BadRequest(new
            {
                message = "Çıkış tarihi, giriş tarihinden sonra olmalıdır."
            });
        }

        var guest = await _context.Guests
            .FirstOrDefaultAsync(guest => guest.Id == request.GuestId);

        if (guest is null)
        {
            return BadRequest(new
            {
                message = "Belirtilen misafir bulunamadı."
            });
        }

        var room = await _context.Rooms
            .FirstOrDefaultAsync(room => room.Id == request.RoomId);

        if (room is null)
        {
            return BadRequest(new
            {
                message = "Belirtilen oda bulunamadı."
            });
        }

        if (room.Status == RoomStatus.Maintenance)
        {
            return Conflict(new
            {
                message = "Bakımda olan odaya rezervasyon yapılamaz."
            });
        }

        var hasConflict = await _context.Reservations.AnyAsync(
            reservation =>
                reservation.RoomId == request.RoomId &&
                (reservation.Status == ReservationStatus.Pending ||
                 reservation.Status == ReservationStatus.Confirmed) &&
                reservation.CheckInDate < request.CheckOutDate &&
                reservation.CheckOutDate > request.CheckInDate);

        if (hasConflict)
        {
            return Conflict(new
            {
                message = "Bu tarihlerde oda için aktif bir rezervasyon mevcut."
            });
        }

        var reservation = new Reservation
        {
            GuestId = guest.Id,
            Guest = guest,
            RoomId = room.Id,
            Room = room,
            CheckInDate = request.CheckInDate,
            CheckOutDate = request.CheckOutDate,
            Status = ReservationStatus.Pending
        };

        _context.Reservations.Add(reservation);

        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetById),
            new { id = reservation.Id },
            reservation);
    }

    [HttpPatch("{id:int}/status")]
    public async Task<IActionResult> UpdateStatus(
        int id,
        UpdateReservationStatusRequest request)
    {
        if (!Enum.IsDefined(typeof(ReservationStatus), request.Status))
        {
            return BadRequest(new
            {
                message = "Geçersiz rezervasyon durumu."
            });
        }

        var reservation = await _context.Reservations
            .FirstOrDefaultAsync(reservation => reservation.Id == id);

        if (reservation is null)
        {
            return NotFound(new
            {
                message = "Rezervasyon bulunamadı."
            });
        }

        var isActive =
            request.Status == ReservationStatus.Pending ||
            request.Status == ReservationStatus.Confirmed;

        if (isActive)
        {
            var hasConflict = await _context.Reservations.AnyAsync(
                other =>
                    other.Id != id &&
                    other.RoomId == reservation.RoomId &&
                    (other.Status == ReservationStatus.Pending ||
                     other.Status == ReservationStatus.Confirmed) &&
                    other.CheckInDate < reservation.CheckOutDate &&
                    other.CheckOutDate > reservation.CheckInDate);

            if (hasConflict)
            {
                return Conflict(new
                {
                    message = "Bu tarih aralığında başka bir aktif rezervasyon var."
                });
            }
        }

        reservation.Status = request.Status;

        await _context.SaveChangesAsync();

        return Ok(reservation);
    }
}
