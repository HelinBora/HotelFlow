
using HotelFlow.API.Models;
using Microsoft.EntityFrameworkCore;

namespace HotelFlow.API.Data;

public class HotelFlowDbContext : DbContext
{
    public HotelFlowDbContext(DbContextOptions<HotelFlowDbContext> options)
        : base(options)
    {
    }

    public DbSet<Room> Rooms => Set<Room>();
}
