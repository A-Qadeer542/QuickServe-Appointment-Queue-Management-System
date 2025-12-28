using Microsoft.EntityFrameworkCore;
using QuickServe.Api.Entities;

namespace QuickServe.Api.Data;

public class QuickServeDbContext : DbContext
{
    public QuickServeDbContext(DbContextOptions<QuickServeDbContext> options) : base(options)
    {
    }

    public DbSet<Business> Businesses => Set<Business>();

    public DbSet<Service> Services => Set<Service>();

    public DbSet<Appointment> Appointments => Set<Appointment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Business>(builder =>
        {
            builder.Property(business => business.Name).IsRequired().HasMaxLength(100);
        });

        modelBuilder.Entity<Service>(builder =>
        {
            builder.Property(service => service.Name).IsRequired().HasMaxLength(100);
            builder.Property(service => service.DurationMinutes).IsRequired();
            builder.HasOne(service => service.Business)
                .WithMany(business => business.Services)
                .HasForeignKey(service => service.BusinessId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Appointment>(builder =>
        {
            builder.Property(appointment => appointment.CustomerName).IsRequired().HasMaxLength(100);
            builder.Property(appointment => appointment.ServiceName).IsRequired().HasMaxLength(100);
            builder.Property(appointment => appointment.AppointmentTime).IsRequired();
            builder.Property(appointment => appointment.Status).IsRequired();
        });
    }
}

