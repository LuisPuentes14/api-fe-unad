using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cie_co.Infraestructure.Migrations
{
    /// <inheritdoc />
    public partial class addrelationtypediscount : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_invoice_detail_discount_id_type_discount",
                table: "invoice_detail_discount",
                column: "id_type_discount");

            migrationBuilder.AddForeignKey(
                name: "invoice_detail_discount_id_type_discount_fkey",
                table: "invoice_detail_discount",
                column: "id_type_discount",
                principalTable: "type_discount",
                principalColumn: "id_type_discount");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "invoice_detail_discount_id_type_discount_fkey",
                table: "invoice_detail_discount");

            migrationBuilder.DropIndex(
                name: "IX_invoice_detail_discount_id_type_discount",
                table: "invoice_detail_discount");
        }
    }
}
