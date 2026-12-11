using System.ComponentModel.DataAnnotations;

namespace GymManagement.API.Models;

public class GymClass
{
    public int Id { get; set; }

    [Required, MaxLength(120)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(500)]
    public string Description { get; set; } = string.Empty;

    public string TrainerId { get; set; } = string.Empty;
    public ApplicationUser Trainer { get; set; } = null!;

    public DateTime ScheduleTime { get; set; }

    [Range(1, 200)]
    public int MaxCapacity { get; set; }

    public ICollection<ClassBooking> Bookings { get; set; } = new List<ClassBooking>();
}