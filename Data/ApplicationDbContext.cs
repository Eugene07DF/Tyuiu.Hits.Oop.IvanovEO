using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace DeliveryApp.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<DeliveryOrder> DeliveryOrders { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<DeliveryOrder>().HasData(
            new DeliveryOrder
            {
                Id = 1,
                ReceiverName = "Иван Иванов",
                PackageWeight = 2.5,
                DeclaredValue = 5000m,
                IsFragile = false,
                Type = DeliveryType.Express,
                TrackingNumber = "EXP-TRACK-001",
                Status = "В пути",
                Details = "Курьер: Алексей (+7-555-0199)",
                CreatedDate = new DateTime(2026, 11, 20, 10, 0, 0)
            },
            new DeliveryOrder
            {
                Id = 2,
                ReceiverName = "Мария Смирнова",
                PackageWeight = 1.2,
                DeclaredValue = 1500m,
                IsFragile = true,
                Type = DeliveryType.Pickup,
                TrackingNumber = "PKP-TRACK-002",
                Status = "Ожидает в ПВЗ",
                Details = "ул. Центральная, д. 5 (хранение 5 дн.)",
                CreatedDate = new DateTime(2026, 11, 22, 14, 30, 0)
            },
            new DeliveryOrder
            {
                Id = 3,
                ReceiverName = "Дмитрий Кузнецов",
                PackageWeight = 5.0,
                DeclaredValue = 12000m,
                IsFragile = true,
                Type = DeliveryType.Courier,
                TrackingNumber = "CUR-TRACK-003",
                Status = "Доставлен",
                Details = "Бесконтактная доставка, фургон",
                CreatedDate = new DateTime(2026, 11, 18, 9, 15, 0),
                FinishDate = new DateTime(2026, 11, 19, 16, 40, 0)
            }
        );
    }
}
