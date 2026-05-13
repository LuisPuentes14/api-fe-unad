using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cie_co.Infraestructure.Migrations
{
    /// <inheritdoc />
    public partial class addrelationtabletax_invoice : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_tax_invoice_id_invoice",
                table: "tax_invoice",
                column: "id_invoice");

            migrationBuilder.CreateIndex(
                name: "IX_tax_invoice_id_type_tax",
                table: "tax_invoice",
                column: "id_type_tax");

            migrationBuilder.AddForeignKey(
                name: "tax_invoice_id_invoice_fkey",
                table: "tax_invoice",
                column: "id_invoice",
                principalTable: "invoice",
                principalColumn: "id_invoice");

            migrationBuilder.AddForeignKey(
                name: "tax_invoice_id_tax_invoice_fkey",
                table: "tax_invoice",
                column: "id_type_tax",
                principalTable: "type_tax",
                principalColumn: "id_type_tax");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "tax_invoice_id_invoice_fkey",
                table: "tax_invoice");

            migrationBuilder.DropForeignKey(
                name: "tax_invoice_id_tax_invoice_fkey",
                table: "tax_invoice");

            migrationBuilder.DropIndex(
                name: "IX_tax_invoice_id_invoice",
                table: "tax_invoice");

            migrationBuilder.DropIndex(
                name: "IX_tax_invoice_id_type_tax",
                table: "tax_invoice");
        }
    }
}
