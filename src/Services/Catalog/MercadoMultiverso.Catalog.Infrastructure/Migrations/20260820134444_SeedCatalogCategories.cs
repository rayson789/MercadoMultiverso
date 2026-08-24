using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MercadoMultiverso.Catalog.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SeedCatalogCategories : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "CreatedAtUtc", "IsActive", "Name" },
                values: new object[,]
                {
                    { new Guid("11111111-1111-1111-1111-111111111111"), new DateTime(2026, 8, 20, 0, 0, 0, 0, DateTimeKind.Utc), true, "Interdimensional Vehicles" },
                    { new Guid("22222222-2222-2222-2222-222222222222"), new DateTime(2026, 8, 20, 0, 0, 0, 0, DateTimeKind.Utc), true, "Improbable Construction" },
                    { new Guid("33333333-3333-3333-3333-333333333333"), new DateTime(2026, 8, 20, 0, 0, 0, 0, DateTimeKind.Utc), true, "Questionable Furniture" },
                    { new Guid("44444444-4444-4444-4444-444444444444"), new DateTime(2026, 8, 20, 0, 0, 0, 0, DateTimeKind.Utc), true, "Conceptual Foods" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333333"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("44444444-4444-4444-4444-444444444444"));
        }
    }
}
