using eb4370u202319440.API.Logistics.Domain.Model.Aggregates;
using eb4370u202319440.API.Logistics.Domain.Model.ValueObjects;
using eb4370u202319440.API.Operations.Domain.Model.Aggregates;
using eb4370u202319440.API.Operations.Domain.Model.Entities;
using eb4370u202319440.API.Operations.Domain.Model.ValueObjects;
using eb4370u202319440.API.Shared.Infrastructure.Persistence.EFC.Configuration.Extensions;
using eb4370u202319440.API.Shared.Infrastructure.Persistence.EFC.Interceptors;
using EntityFrameworkCore.CreatedUpdatedDate.Extensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using OperationsDeliveryZone = eb4370u202319440.API.Operations.Domain.Model.ValueObjects.DeliveryZone;

namespace eb4370u202319440.API.Shared.Infrastructure.Persistence.EFC.Configuration;

/// <summary>
/// Application database context for the URBANFOOD platform.
/// </summary>
/// <remarks>
/// Author: Dhilsen Armil Mallqui Vilca
/// </remarks>
public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    /// <inheritdoc />
    protected override void OnConfiguring(DbContextOptionsBuilder builder)
    {
        builder.AddCreatedUpdatedInterceptor();
        builder.AddInterceptors(new AuditableEntityInterceptor());
        base.OnConfiguring(builder);
    }

    /// <inheritdoc />
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        ConfigureRider(builder);
        ConfigureCustomer(builder);
        ConfigureDelivery(builder);

        builder.UseSnakeCaseNamingConvention();
    }

    private static void ConfigureRider(ModelBuilder builder)
    {
        builder.Entity<Rider>().ToTable("riders", "urbanfood");
        builder.Entity<Rider>().HasKey(rider => rider.Id);
        builder.Entity<Rider>().Property(rider => rider.Id).IsRequired().ValueGeneratedOnAdd();
        builder.Entity<Rider>()
            .Property(rider => rider.VehiclePlate)
            .HasConversion(
                vehiclePlate => vehiclePlate.Value,
                value => new VehiclePlate(value),
                new ValueComparer<VehiclePlate>(
                    (left, right) => left!.Value == right!.Value,
                    vehiclePlate => vehiclePlate.Value.GetHashCode(),
                    vehiclePlate => new VehiclePlate(vehiclePlate.Value)))
            .HasMaxLength(8)
            .IsRequired();
        builder.Entity<Rider>()
            .HasIndex(rider => rider.VehiclePlate)
            .IsUnique();
        builder.Entity<Rider>().Property(rider => rider.IsAvailable).IsRequired();
        builder.Entity<Rider>()
            .Property(rider => rider.DeliveryZone)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();
        builder.Entity<Rider>().Property(rider => rider.CreatedAt);
        builder.Entity<Rider>().Property(rider => rider.UpdatedAt);
    }

    private static void ConfigureCustomer(ModelBuilder builder)
    {
        builder.Entity<Customer>().ToTable("customers", "urbanfood");
        builder.Entity<Customer>().HasKey(customer => customer.Id);
        builder.Entity<Customer>().Property(customer => customer.Id).IsRequired().ValueGeneratedOnAdd();
        builder.Entity<Customer>().Property(customer => customer.FirstName).HasMaxLength(100).IsRequired();
        builder.Entity<Customer>().Property(customer => customer.LastName).HasMaxLength(100).IsRequired();
        builder.Entity<Customer>()
            .Property(customer => customer.DeliveryZone)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Entity<Customer>().HasData(
            new
            {
                Id = 1,
                FirstName = "Carla",
                LastName = "Rojas",
                DeliveryZone = OperationsDeliveryZone.LimaNorte
            },
            new
            {
                Id = 2,
                FirstName = "Luis",
                LastName = "Gutiérrez",
                DeliveryZone = OperationsDeliveryZone.LimaOeste
            },
            new
            {
                Id = 3,
                FirstName = "Ana",
                LastName = "Torres",
                DeliveryZone = OperationsDeliveryZone.Callao
            });
    }

    private static void ConfigureDelivery(ModelBuilder builder)
    {
        builder.Entity<Delivery>().ToTable("deliveries", "urbanfood");
        builder.Entity<Delivery>().HasKey(delivery => delivery.Id);
        builder.Entity<Delivery>().Property(delivery => delivery.Id).IsRequired().ValueGeneratedOnAdd();
        builder.Entity<Delivery>().Property(delivery => delivery.CustomerId).IsRequired();
        builder.Entity<Delivery>().Property(delivery => delivery.RiderId).IsRequired();
        builder.Entity<Delivery>().Property(delivery => delivery.ScheduledAt).IsRequired(false);
        builder.Entity<Delivery>()
            .Property(delivery => delivery.State)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();
        builder.Entity<Delivery>().Property(delivery => delivery.CreatedAt);
        builder.Entity<Delivery>().Property(delivery => delivery.UpdatedAt);
        builder.Entity<Delivery>()
            .HasIndex(delivery => delivery.CustomerId);
    }
}
