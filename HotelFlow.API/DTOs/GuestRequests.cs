
using System.ComponentModel.DataAnnotations;

namespace HotelFlow.API.DTOs;

public class CreateGuestRequest
{
    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string FullName { get; set; } = string.Empty;

    [EmailAddress]
    [StringLength(150)]
    public string? Email { get; set; }

    [StringLength(30)]
    public string? Phone { get; set; }
}
