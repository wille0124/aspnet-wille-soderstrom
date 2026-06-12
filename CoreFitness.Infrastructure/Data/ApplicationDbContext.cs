using CoreFitness.Domain.Entities;
using CoreFitness.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CoreFitness.Infrastructure.Data;

public class ApplicationDbContext
    : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Membership> Memberships => Set<Membership>();

    public DbSet<GymClass> GymClasses => Set<GymClass>();

    public DbSet<Booking> Bookings => Set<Booking>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Membership>(entity =>
        {
            entity.HasKey(membership => membership.Id);

            entity.Property(membership => membership.UserId)
                .IsRequired();

            entity.Property(membership => membership.MembershipType)
                .HasMaxLength(50)
                .IsRequired();

            entity.HasIndex(membership => membership.UserId)
                .IsUnique();

            entity.HasOne<ApplicationUser>()
                .WithOne()
                .HasForeignKey<Membership>(
                    membership => membership.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<GymClass>(entity =>
        {
            entity.HasKey(gymClass => gymClass.Id);

            entity.Property(gymClass => gymClass.Name)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(gymClass => gymClass.Instructor)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(gymClass => gymClass.Category)
                .HasMaxLength(100)
                .IsRequired();

            entity.HasIndex(gymClass => gymClass.StartTime);
        });

        builder.Entity<Booking>(entity =>
        {
            entity.HasKey(booking => booking.Id);

            entity.Property(booking => booking.UserId)
                .IsRequired();

            entity.HasIndex(booking => new
            {
                booking.UserId,
                booking.GymClassId
            })
                .IsUnique();

            entity.HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(booking => booking.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne<GymClass>()
                .WithMany()
                .HasForeignKey(booking => booking.GymClassId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
