using System.Security.Claims;
using GymManagement.API.Data;
using GymManagement.API.DTOs;
using GymManagement.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClassesController : ControllerBase
{
    private readonly AppDbContext _context;

    public ClassesController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var classes = await _context.GymClasses
            .Include(c => c.Trainer)
            .Include(c => c.Bookings)
            .OrderBy(c => c.ScheduleTime)
            .Select(c => new
            {
                c.Id,
                c.Title,
                c.Description,
                TrainerName = c.Trainer.FullName,
                c.ScheduleTime,
                c.MaxCapacity,
                BookedCount = c.Bookings.Count(b => b.Status == "Confirmed"),
                AvailableSpots = c.MaxCapacity - c.Bookings.Count(b => b.Status == "Confirmed")
            })
            .ToListAsync();

        return Ok(classes);
    }

    [Authorize(Roles = "Admin,Trainer")]
    [HttpPost]
    public async Task<IActionResult> Create(CreateGymClassDto dto)
    {
        var trainerId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        var gymClass = new GymClass
        {
            Title = dto.Title,
            Description = dto.Description,
            TrainerId = trainerId,
            ScheduleTime = dto.ScheduleTime,
            MaxCapacity = dto.MaxCapacity
        };

        _context.GymClasses.Add(gymClass);
        await _context.SaveChangesAsync();

        return Ok(new
        {
            gymClass.Id,
            gymClass.Title,
            gymClass.ScheduleTime,
            gymClass.MaxCapacity
        });
    }

    [Authorize]
    [HttpPost("{id:int}/book")]
    public async Task<IActionResult> BookClass(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        var hasActiveSub = await _context.Subscriptions
            .AnyAsync(s => s.MemberId == userId && s.Status == "Active" && s.EndDate > DateTime.UtcNow);

        if (!hasActiveSub)
            return BadRequest(new { message = "You need an active subscription to book a class." });

        var gymClass = await _context.GymClasses
            .Include(c => c.Bookings)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (gymClass is null)
            return NotFound(new { message = "Class not found." });

        var alreadyBooked = gymClass.Bookings.Any(b => b.MemberId == userId && b.Status == "Confirmed");
        if (alreadyBooked)
            return BadRequest(new { message = "You have already booked this class." });

        var confirmedCount = gymClass.Bookings.Count(b => b.Status == "Confirmed");
        if (confirmedCount >= gymClass.MaxCapacity)
            return BadRequest(new { message = "Class is full." });

        var booking = new ClassBooking
        {
            GymClassId = id,
            MemberId = userId,
            Status = "Confirmed"
        };

        _context.ClassBookings.Add(booking);
        await _context.SaveChangesAsync();

        return Ok(new { message = "Class booked successfully.", booking.Id });
    }

    [Authorize]
    [HttpDelete("{id:int}/cancel-booking")]
    public async Task<IActionResult> CancelBooking(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        var booking = await _context.ClassBookings
            .FirstOrDefaultAsync(b => b.GymClassId == id && b.MemberId == userId && b.Status == "Confirmed");

        if (booking is null)
            return NotFound(new { message = "Booking not found." });

        booking.Status = "Cancelled";
        await _context.SaveChangesAsync();

        return Ok(new { message = "Booking cancelled." });
    }

    [Authorize(Roles = "Admin")]
    [HttpGet("dashboard")]
    public async Task<IActionResult> GetDashboardStats()
    {
        var totalUsers = await _context.Users.CountAsync();
        var activeSubscriptions = await _context.Subscriptions
            .CountAsync(s => s.Status == "Active" && s.EndDate > DateTime.UtcNow);

        var totalRevenue = await _context.Subscriptions
            .Include(s => s.MembershipPlan)
            .SumAsync(s => (decimal?)s.MembershipPlan.Price) ?? 0m;

        var totalClasses = await _context.GymClasses.CountAsync();
        var totalBookings = await _context.ClassBookings.CountAsync(b => b.Status == "Confirmed");

        var topPlan = await _context.Subscriptions
            .GroupBy(s => s.MembershipPlan.Name)
            .Select(g => new { PlanName = g.Key, SubscribersCount = g.Count() })
            .OrderByDescending(x => x.SubscribersCount)
            .FirstOrDefaultAsync();

        return Ok(new
        {
            TotalUsers = totalUsers,
            ActiveSubscriptions = activeSubscriptions,
            TotalRevenue = totalRevenue,
            TotalClasses = totalClasses,
            TotalConfirmedBookings = totalBookings,
            MostPopularPlan = topPlan
        });
    }
}