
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
            .Include(r => r.Guest)
            .Include(r => r.Room)
            .OrderBy(r => r.CheckInDate)
            .ToListAsync();

        return Ok(reservations);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Reservation>> GetById(int id)
    {
        var reservation = await _context.Reservations
            .AsNoTracking()
            .Include(r => r.Guest)
            .Include(r => r.Room)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (reservation is null)
        {
            return NotFound(new
            {
                message = "Rezervasyon bulunamadı."
            });
        }

        return Ok(reservation);
    }

    [Authorize(Roles = "Admin,Reception")]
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
            .FirstOrDefaultAsync(g => g.Id == request.GuestId);

        if (guest is null)
        {
            return BadRequest(new
            {
                message = "Belirtilen misafir bulunamadı."
            });
        }

        var room = await _context.Rooms
            .FirstOrDefaultAsync(r => r.Id == request.RoomId);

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

        var hasConflict = await _context.Reservations.AnyAsync(r =>
            r.RoomId == request.RoomId &&
            (r.Status == ReservationStatus.Pending ||
             r.Status == ReservationStatus.Confirmed ||
             r.Status == ReservationStatus.CheckedIn) &&
            r.CheckInDate < request.CheckOutDate &&
            r.CheckOutDate > request.CheckInDate);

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
            RoomId = room.Id,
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

    [Authorize(Roles = "Admin,Reception")]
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

        if (request.Status == ReservationStatus.Completed ||
            request.Status == ReservationStatus.CheckedIn)
        {
            return BadRequest(new
            {
                message = "Konaklama durumları check-in ve check-out işlemleriyle değiştirilmelidir."
            });
        }

        var reservation = await _context.Reservations
            .FirstOrDefaultAsync(r => r.Id == id);

        if (reservation is null)
        {
            return NotFound(new
            {
                message = "Rezervasyon bulunamadı."
            });
        }

        if (reservation.Status == ReservationStatus.Cancelled ||
            reservation.Status == ReservationStatus.Completed ||
            reservation.Status == ReservationStatus.CheckedIn)
        {
            return Conflict(new
            {
                message = "Bu rezervasyonun durumu bu işlemle değiştirilemez."
            });
        }

        if (reservation.Status == ReservationStatus.Confirmed &&
            request.Status == ReservationStatus.Pending)
        {
            return Conflict(new
            {
                message = "Onaylanmış rezervasyon tekrar beklemeye alınamaz."
            });
        }

        if (request.Status == ReservationStatus.Pending ||
            request.Status == ReservationStatus.Confirmed)
        {
            var hasConflict = await _context.Reservations.AnyAsync(other =>
                other.Id != id &&
                other.RoomId == reservation.RoomId &&
                (other.Status == ReservationStatus.Pending ||
                 other.Status == ReservationStatus.Confirmed ||
                 other.Status == ReservationStatus.CheckedIn) &&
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

    // POST: api/Reservations/{id}/check-in
    [Authorize(Roles = "Admin,Reception")]
    [HttpPost("{id:int}/check-in")]
    public async Task<IActionResult> CheckIn(int id)
    {
        var reservation = await _context.Reservations
            .Include(r => r.Room)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (reservation is null)
        {
            return NotFound(new
            {
                message = "Rezervasyon bulunamadı."
            });
        }

        if (reservation.Status != ReservationStatus.Confirmed)
        {
            return Conflict(new
            {
                message = "Check-in için rezervasyon onaylanmış olmalıdır."
            });
        }

        var today = DateOnly.FromDateTime(DateTime.Now);

        if (today < reservation.CheckInDate)
        {
            return Conflict(new
            {
                message = "Misafirin giriş tarihi henüz gelmedi."
            });
        }

        if (today >= reservation.CheckOutDate)
        {
            return Conflict(new
            {
                message = "Rezervasyonun çıkış tarihi gelmiş veya geçmiş."
            });
        }

        if (reservation.Room.Status != RoomStatus.Available)
        {
            return Conflict(new
            {
                message = "Oda müsait değil; oda durumunu kontrol edin."
            });
        }

        var anotherActiveStay = await _context.Reservations.AnyAsync(other =>
            other.Id != id &&
            other.RoomId == reservation.RoomId &&
            other.Status == ReservationStatus.CheckedIn);

        if (anotherActiveStay)
        {
            return Conflict(new
            {
                message = "Bu odada devam eden başka bir konaklama var."
            });
        }

        reservation.Status = ReservationStatus.CheckedIn;
        reservation.Room.Status = RoomStatus.Occupied;

        await _context.SaveChangesAsync();

        return Ok(new
        {
            message = "Check-in başarılı.",
            reservationId = reservation.Id,
            roomId = reservation.RoomId,
            reservationStatus = reservation.Status.ToString(),
            roomStatus = reservation.Room.Status.ToString()
        });
    }

    // POST: api/Reservations/{id}/check-out
    [Authorize(Roles = "Admin,Reception")]
    [HttpPost("{id:int}/check-out")]
    public async Task<IActionResult> CheckOut(int id)
    {
        var reservation = await _context.Reservations
            .Include(r => r.Room)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (reservation is null)
        {
            return NotFound(new
            {
                message = "Rezervasyon bulunamadı."
            });
        }

        if (reservation.Status != ReservationStatus.CheckedIn)
        {
            return Conflict(new
            {
                message = "Check-out için misafirin aktif konaklaması olmalıdır."
            });
        }

        reservation.Status = ReservationStatus.Completed;
        reservation.Room.Status = RoomStatus.Cleaning;

        await _context.SaveChangesAsync();

        return Ok(new
        {
            message = "Check-out başarılı. Oda temizliğe alındı.",
            reservationId = reservation.Id,
            roomId = reservation.RoomId,
            reservationStatus = reservation.Status.ToString(),
            roomStatus = reservation.Room.Status.ToString()
        });
    }
}
