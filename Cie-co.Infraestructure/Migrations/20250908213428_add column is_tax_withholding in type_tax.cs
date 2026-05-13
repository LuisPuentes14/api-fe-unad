using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cie_co.Infraestructure.Migrations
{
    /// <inheritdoc />
    public partial class addcolumnis_tax_withholdingintype_tax : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "is_tax_withholding",
                table: "type_tax",
                type: "boolean",
                nullable: true,
                defaultValue: true);

            migrationBuilder.Sql("UPDATE type_tax SET is_tax_withholding = false; ");

            migrationBuilder.Sql("UPDATE type_tax SET is_tax_withholding = true WHERE code IN ('05','06','07'); ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "is_tax_withholding",
                table: "type_tax");
        }
    }
}
