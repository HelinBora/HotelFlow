
using System.ComponentModel.DataAnnotations;
using HotelFlow.API.Models;

namespace HotelFlow.API.DTOs;

public class CreateRoomRequest
{
    [Required]
    [StringLength(20, MinimumLength = 1)]
    public string RoomNumber { get; set; } = string.Empty;

    [Required]
    [StringLength(50, MinimumLength = 1)]
    public string RoomType { get; set; } = string.Empty;

    [Range(-10, 100)]
    public int Floor { get; set; }
}

public class UpdateRoomRequest
{
    [Required]
    [StringLength(20, MinimumLength = 1)]
    public string RoomNumber { get; set; } = string.Empty;

    [Required]
    [StringLength(50, MinimumLength = 1)]
    public string RoomType { get; set; } = string.Empty;

    [Range(-10, 100)]
    public int Floor { get; set; }
}

public class UpdateRoomStatusRequest
{
    public RoomStatus Status { get; set; }
}
