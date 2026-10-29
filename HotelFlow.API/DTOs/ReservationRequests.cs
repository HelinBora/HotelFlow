
using HotelFlow.API.Models;

namespace HotelFlow.API.DTOs;

public class CreateReservationRequest
{
    public int GuestId { get; set; }

    public int RoomId { get; set; }

    public DateOnly CheckInDate { get; set; }

    public DateOnly CheckOutDate { get; set; }
}

public class UpdateReservationStatusRequest
{
    public ReservationStatus Status { get; set; }
}
