
namespace HotelFlow.API.Models;

public class Room
{
    public int Id { get; set; }

    public string RoomNumber { get; set; } = string.Empty;

    public string RoomType { get; set; } = string.Empty;

    public int Floor { get; set; }

    public RoomStatus Status { get; set; } = RoomStatus.Available;
}
