namespace GymManagement.API.Models;

public class ClassBooking
{
    public int Id { get; set; }

    public int GymClassId { get; set; }
    public GymClass GymClass { get; set; } = null!;

    public string MemberId { get; set; } = string.Empty;
    public ApplicationUser Member { get; set; } = null!;

    public DateTime BookedAt { get; set; } = DateTime.UtcNow;
    public string Status { get; set; } = "Confirmed";
}