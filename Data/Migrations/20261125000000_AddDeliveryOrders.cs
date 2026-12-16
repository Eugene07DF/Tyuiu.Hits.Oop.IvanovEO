using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DeliveryApp.Data.Migrations
{
    public partial class AddDeliveryOrders : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DeliveryOrders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ReceiverName = table.Column<string>(type: "TEXT", nullable: false),
                    PackageWeight = table.Column<double>(type: "REAL", nullable: false),
                    DeclaredValue = table.Column<decimal>(type: "TEXT", nullable: false),
                    IsFragile = table.Column<bool>(type: "INTEGER", nullable: false),
                    Type = table.Column<int>(type: "INTEGER", nullable: false),
                    TrackingNumber = table.Column<string>(type: "TEXT", nullable: false),
                    Status = table.Column<string>(type: "TEXT", nullable: false),
                    Details = table.Column<string>(type: "TEXT", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    FinishDate = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DeliveryOrders", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "DeliveryOrders",
                columns: new[] { "Id", "CreatedDate", "DeclaredValue", "Details", "FinishDate", "IsFragile", "PackageWeight", "ReceiverName", "Status", "TrackingNumber", "Type" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 11, 20, 10, 0, 0, 0, DateTimeKind.Unspecified), 5000m, "Курьер: Алексей (+7-555-0199)", null, false, 2.5, "Иван Иванов", "В пути", "EXP-TRACK-001", 1 },
                    { 2, new DateTime(2026, 11, 22, 14, 30, 0, 0, DateTimeKind.Unspecified), 1500m, "ул. Центральная, д. 5 (хранение 5 дн.)", null, true, 1.2, "Мария Смирнова", "Ожидает в ПВЗ", "PKP-TRACK-002", 2 },
                    { 3, new DateTime(2026, 11, 18, 9, 15, 0, 0, DateTimeKind.Unspecified), 12000m, "Бесконтактная доставка, фургон", new DateTime(2026, 11, 19, 16, 40, 0, 0, DateTimeKind.Unspecified), true, 5.0, "Дмитрий Кузнецов", "Доставлен", "CUR-TRACK-003", 0 }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DeliveryOrders");
        }
    }
}
