using Microsoft.AspNetCore.Identity;

namespace GymManagement.API.Models;

public class ApplicationUser : IdentityUser
{
    public string FullName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Subscription> Subscriptions { get; set; } = new List<Subscription>();
    public ICollection<GymClass> TrainedClasses { get; set; } = new List<GymClass>();
    public ICollection<ClassBooking> ClassBookings { get; set; } = new List<ClassBooking>();
}