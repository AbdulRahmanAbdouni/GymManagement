namespace GymManagement.API.Models;

public class Subscription
{
    public int Id { get; set; }

    public string MemberId { get; set; } = string.Empty;
    public ApplicationUser Member { get; set; } = null!;

    public int MembershipPlanId { get; set; }
    public MembershipPlan MembershipPlan { get; set; } = null!;

    public DateTime StartDate { get; set; } = DateTime.UtcNow;
    public DateTime EndDate { get; set; }
    public string Status { get; set; } = "Active";
}