using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Smarthome.Infrastucture.Migrations
{
    /// <inheritdoc />
    public partial class SeedVariantAttributes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Seed Variant Attributes
            migrationBuilder.InsertData(
                table: "VariantAttribute",
                columns: new[] { "Id", "Name", "DisplayName", "SortOrder", "CreatedDate" },
                values: new object[,]
                {
                    { 1, "Color", "Màu sắc", 1, DateTime.UtcNow },
                    { 2, "Size", "Kích thước", 2, DateTime.UtcNow },
                    { 3, "Storage", "Dung lượng", 3, DateTime.UtcNow },
                    { 4, "Material", "Chất liệu", 4, DateTime.UtcNow }
                });

            // Seed Variant Values for Color
            migrationBuilder.InsertData(
                table: "VariantValue",
                columns: new[] { "Id", "Value", "DisplayValue", "SortOrder", "VariantAttributeId", "CreatedDate" },
                values: new object[,]
                {
                    { 1, "Red", "Đỏ", 1, 1, DateTime.UtcNow },
                    { 2, "Blue", "Xanh dương", 2, 1, DateTime.UtcNow },
                    { 3, "Black", "Đen", 3, 1, DateTime.UtcNow },
                    { 4, "White", "Trắng", 4, 1, DateTime.UtcNow },
                    { 5, "Silver", "Bạc", 5, 1, DateTime.UtcNow }
                });

            // Seed Variant Values for Size
            migrationBuilder.InsertData(
                table: "VariantValue",
                columns: new[] { "Id", "Value", "DisplayValue", "SortOrder", "VariantAttributeId", "CreatedDate" },
                values: new object[,]
                {
                    { 6, "S", "Nhỏ", 1, 2, DateTime.UtcNow },
                    { 7, "M", "Vừa", 2, 2, DateTime.UtcNow },
                    { 8, "L", "Lớn", 3, 2, DateTime.UtcNow },
                    { 9, "XL", "Rất lớn", 4, 2, DateTime.UtcNow }
                });

            // Seed Variant Values for Storage
            migrationBuilder.InsertData(
                table: "VariantValue",
                columns: new[] { "Id", "Value", "DisplayValue", "SortOrder", "VariantAttributeId", "CreatedDate" },
                values: new object[,]
                {
                    { 10, "64GB", "64GB", 1, 3, DateTime.UtcNow },
                    { 11, "128GB", "128GB", 2, 3, DateTime.UtcNow },
                    { 12, "256GB", "256GB", 3, 3, DateTime.UtcNow },
                    { 13, "512GB", "512GB", 4, 3, DateTime.UtcNow }
                });

            // Seed Variant Values for Material
            migrationBuilder.InsertData(
                table: "VariantValue",
                columns: new[] { "Id", "Value", "DisplayValue", "SortOrder", "VariantAttributeId", "CreatedDate" },
                values: new object[,]
                {
                    { 14, "Plastic", "Nhựa", 1, 4, DateTime.UtcNow },
                    { 15, "Metal", "Kim loại", 2, 4, DateTime.UtcNow },
                    { 16, "Wood", "Gỗ", 3, 4, DateTime.UtcNow },
                    { 17, "Glass", "Kính", 4, 4, DateTime.UtcNow }
                });

            // Reset identity seed
            migrationBuilder.Sql("DBCC CHECKIDENT ('VariantAttribute', RESEED, 4)");
            migrationBuilder.Sql("DBCC CHECKIDENT ('VariantValue', RESEED, 17)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Delete seeded variant values
            migrationBuilder.DeleteData(
                table: "VariantValue",
                keyColumn: "Id",
                keyValues: new object[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17 });

            // Delete seeded variant attributes
            migrationBuilder.DeleteData(
                table: "VariantAttribute",
                keyColumn: "Id",
                keyValues: new object[] { 1, 2, 3, 4 });
        }
    }
}
