using System.ComponentModel.DataAnnotations;

namespace GymManagement.API.DTOs;

public class CreatePlanDto
{
    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500)]
    public string Description { get; set; } = string.Empty;

    [Range(0.01, 100000)]
    public decimal Price { get; set; }

    [Range(1, 3650)]
    public int DurationInDays { get; set; }
}

public class CreateSubscriptionDto
{
    [Required]
    public int MembershipPlanId { get; set; }
}

public class CreateGymClassDto
{
    [Required, MaxLength(120)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(500)]
    public string Description { get; set; } = string.Empty;

    [Required]
    public DateTime ScheduleTime { get; set; }

    [Range(1, 200)]
    public int MaxCapacity { get; set; }
}