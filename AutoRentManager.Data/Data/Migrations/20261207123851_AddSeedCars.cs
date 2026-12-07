using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AutoRentManager.Data.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddSeedCars : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 2,
                column: "RegistrationNumber",
                value: "CB0001AA");

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 3,
                column: "RegistrationNumber",
                value: "CB0002AA");

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 8,
                column: "RegistrationNumber",
                value: "CB0450AA");

            migrationBuilder.InsertData(
                table: "Cars",
                columns: new[] { "Id", "Brand", "Category", "Description", "FuelType", "ImageUrl", "Model", "PricePerDay", "RegistrationNumber", "TransmissionType", "Year" },
                values: new object[,]
                {
                    { 16, "Mercedes-Benz", 1, "Comfortable luxury sedan with excellent performance.", 1, "/images/cars/merce350.jpg", "E350", 145.00m, "CB3500AA", 1, 2021 },
                    { 17, "Audi", 1, "Elegant business sedan with premium comfort.", 1, "/images/cars/AudiA6.jpg", "A6", 155.00m, "CB6000AA", 1, 2022 },
                    { 18, "Toyota", 0, "Reliable and economical car for everyday driving.", 0, "/images/cars/Toyota.jpg", "Corolla", 85.00m, "CB2100AA", 1, 2021 },
                    { 19, "Volkswagen", 1, "Spacious sedan suitable for long journeys.", 1, "/images/cars/Passat.jpg", "Passat", 120.00m, "CB2200AA", 1, 2022 },
                    { 20, "Audi", 2, "Premium SUV offering comfort and practicality.", 1, "/images/cars/Q6.jpg", "Q5", 165.00m, "CB5200AA", 1, 2022 },
                    { 21, "Skoda", 0, "Practical and economical family car.", 1, "/images/cars/Skoda.jpg", "Octavia", 95.00m, "CB1300AA", 0, 2021 },
                    { 22, "Porsche", 2, "Premium SUV combining sporty performance and everyday comfort.", 0, "/images/cars/porsce.jpg", "Macan", 220.00m, "CB2200BB", 1, 2022 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 2,
                column: "RegistrationNumber",
                value: "CB0000AA");

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 3,
                column: "RegistrationNumber",
                value: "CB0000AA");

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 8,
                column: "RegistrationNumber",
                value: "CB0000AA");
        }
    }
}
