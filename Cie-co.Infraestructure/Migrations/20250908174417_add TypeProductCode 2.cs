using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cie_co.Infraestructure.Migrations
{
    /// <inheritdoc />
    public partial class addTypeProductCode2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "type_product_code",
                columns: new[] { "id_type_product_code", "code", "identifier", "name" },
                values: new object[] { 4L, "", "999", "Estándar de adopción del contribuyente" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "type_product_code",
                keyColumn: "id_type_product_code",
                keyValue: 4L);
        }
    }
}
