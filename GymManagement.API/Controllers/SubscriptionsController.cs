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
[Authorize]
public class SubscriptionsController : ControllerBase
{
    private readonly AppDbContext _context;

    public SubscriptionsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<IActionResult> Subscribe(CreateSubscriptionDto dto)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        var plan = await _context.MembershipPlans
            .FirstOrDefaultAsync(p => p.Id == dto.MembershipPlanId && p.IsActive);

        if (plan is null)
            return NotFound(new { message = "Active membership plan not found." });

        var hasActive = await _context.Subscriptions
            .AnyAsync(s => s.MemberId == userId && s.Status == "Active" && s.EndDate > DateTime.UtcNow);

        if (hasActive)
            return BadRequest(new { message = "You already have an active subscription." });

        var startDate = DateTime.UtcNow;
        var subscription = new Subscription
        {
            MemberId = userId,
            MembershipPlanId = plan.Id,
            StartDate = startDate,
            EndDate = startDate.AddDays(plan.DurationInDays),
            Status = "Active"
        };

        _context.Subscriptions.Add(subscription);
        await _context.SaveChangesAsync();

        return Ok(new
        {
            subscription.Id,
            Plan = plan.Name,
            plan.Price,
            subscription.StartDate,
            subscription.EndDate,
            subscription.Status
        });
    }

    [HttpGet("my")]
    public async Task<IActionResult> GetMySubscriptions()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        var subs = await _context.Subscriptions
            .Include(s => s.MembershipPlan)
            .Where(s => s.MemberId == userId)
            .OrderByDescending(s => s.StartDate)
            .ToListAsync();

        var result = subs.Select(s => new
        {
            s.Id,
            PlanName = s.MembershipPlan.Name,
            Price = s.MembershipPlan.Price,
            s.StartDate,
            s.EndDate,
            s.Status,
            DaysRemaining = s.Status == "Active" && s.EndDate > DateTime.UtcNow
                ? (int)(s.EndDate - DateTime.UtcNow).TotalDays
                : 0
        });

        return Ok(result);
    }

    [HttpPut("{id:int}/cancel")]
    public async Task<IActionResult> Cancel(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var isAdmin = User.IsInRole("Admin");

        var sub = await _context.Subscriptions.FindAsync(id);
        if (sub is null)
            return NotFound(new { message = "Subscription not found." });

        if (!isAdmin && sub.MemberId != userId)
            return Forbid();

        sub.Status = "Cancelled";
        await _context.SaveChangesAsync();
        return Ok(new { message = "Subscription cancelled." });
    }

    [Authorize(Roles = "Admin")]
    [HttpGet("all")]
    public async Task<IActionResult> GetAll([FromQuery] string? status)
    {
        var query = _context.Subscriptions
            .Include(s => s.Member)
            .Include(s => s.MembershipPlan)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(s => s.Status == status);

        var list = await query
            .OrderByDescending(s => s.StartDate)
            .Select(s => new
            {
                s.Id,
                MemberName = s.Member.FullName,
                MemberEmail = s.Member.Email,
                PlanName = s.MembershipPlan.Name,
                Price = s.MembershipPlan.Price,
                s.StartDate,
                s.EndDate,
                s.Status
            })
            .ToListAsync();

        return Ok(list);
    }
}