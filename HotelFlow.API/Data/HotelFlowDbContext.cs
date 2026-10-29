using HotelFlow.API.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace HotelFlow.API.Data;

public class HotelFlowDbContext
    : IdentityDbContext<ApplicationUser>
{
    public HotelFlowDbContext(
        DbContextOptions<HotelFlowDbContext> options)
        : base(options)
    {
    }

    public DbSet<Room> Rooms => Set<Room>();
    public DbSet<Guest> Guests => Set<Guest>();
    public DbSet<Reservation> Reservations => Set<Reservation>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Reservation>()
            .HasOne(reservation => reservation.Guest)
            .WithMany()
            .HasForeignKey(reservation => reservation.GuestId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Reservation>()
            .HasOne(reservation => reservation.Room)
            .WithMany()
            .HasForeignKey(reservation => reservation.RoomId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Reservation>()
            .HasIndex(reservation => new
            {
                reservation.RoomId,
                reservation.CheckInDate,
                reservation.CheckOutDate
            });
    }
}