using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cie_co.Infraestructure.Migrations
{
    /// <inheritdoc />
    public partial class addcolumnstotal_taxestotal_chargestotal_discountsininvoice_detail : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "total_charges",
                table: "invoice_detail",
                type: "numeric(10,2)",
                precision: 10,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "total_discounts",
                table: "invoice_detail",
                type: "numeric(10,2)",
                precision: 10,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "total_taxes",
                table: "invoice_detail",
                type: "numeric(10,2)",
                precision: 10,
                scale: 2,
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "total_charges",
                table: "invoice_detail");

            migrationBuilder.DropColumn(
                name: "total_discounts",
                table: "invoice_detail");

            migrationBuilder.DropColumn(
                name: "total_taxes",
                table: "invoice_detail");
        }
    }
}
