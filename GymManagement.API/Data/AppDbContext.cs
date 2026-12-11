using GymManagement.API.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.API.Data;

public class AppDbContext : IdentityDbContext<ApplicationUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<MembershipPlan> MembershipPlans => Set<MembershipPlan>();
    public DbSet<Subscription> Subscriptions => Set<Subscription>();
    public DbSet<GymClass> GymClasses => Set<GymClass>();
    public DbSet<ClassBooking> ClassBookings => Set<ClassBooking>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<MembershipPlan>()
            .Property(p => p.Price)
            .HasPrecision(10, 2);

        builder.Entity<Subscription>()
            .HasOne(s => s.Member)
            .WithMany(u => u.Subscriptions)
            .HasForeignKey(s => s.MemberId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Subscription>()
            .HasOne(s => s.MembershipPlan)
            .WithMany(p => p.Subscriptions)
            .HasForeignKey(s => s.MembershipPlanId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<GymClass>()
            .HasOne(c => c.Trainer)
            .WithMany(u => u.TrainedClasses)
            .HasForeignKey(c => c.TrainerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<ClassBooking>()
            .HasOne(b => b.Member)
            .WithMany(u => u.ClassBookings)
            .HasForeignKey(b => b.MemberId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<ClassBooking>()
            .HasOne(b => b.GymClass)
            .WithMany(c => c.Bookings)
            .HasForeignKey(b => b.GymClassId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}