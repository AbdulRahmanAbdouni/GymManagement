using GymManagement.API.Data;
using GymManagement.API.DTOs;
using GymManagement.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PlansController : ControllerBase
{
    private readonly AppDbContext _context;

    public PlansController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? search, [FromQuery] decimal? maxPrice)
    {
        var query = _context.MembershipPlans.Where(p => p.IsActive).AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(p => p.Name.Contains(search) || p.Description.Contains(search));

        if (maxPrice.HasValue)
            query = query.Where(p => p.Price <= maxPrice.Value);

        var plans = await query
            .OrderBy(p => p.Price)
            .Select(p => new { p.Id, p.Name, p.Description, p.Price, p.DurationInDays })
            .ToListAsync();

        return Ok(plans);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var plan = await _context.MembershipPlans
            .Where(p => p.Id == id)
            .Select(p => new { p.Id, p.Name, p.Description, p.Price, p.DurationInDays, p.IsActive })
            .FirstOrDefaultAsync();

        return plan is null ? NotFound(new { message = "Plan not found." }) : Ok(plan);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Create(CreatePlanDto dto)
    {
        var plan = new MembershipPlan
        {
            Name = dto.Name,
            Description = dto.Description,
            Price = dto.Price,
            DurationInDays = dto.DurationInDays
        };

        _context.MembershipPlans.Add(plan);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = plan.Id }, new
        {
            plan.Id,
            plan.Name,
            plan.Description,
            plan.Price,
            plan.DurationInDays
        });
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, CreatePlanDto dto)
    {
        var plan = await _context.MembershipPlans.FindAsync(id);
        if (plan is null)
            return NotFound(new { message = "Plan not found." });

        plan.Name = dto.Name;
        plan.Description = dto.Description;
        plan.Price = dto.Price;
        plan.DurationInDays = dto.DurationInDays;

        await _context.SaveChangesAsync();
        return Ok(new { message = "Plan updated successfully." });
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var plan = await _context.MembershipPlans.FindAsync(id);
        if (plan is null)
            return NotFound(new { message = "Plan not found." });

        plan.IsActive = false;
        await _context.SaveChangesAsync();
        return Ok(new { message = "Plan deactivated successfully." });
    }
}