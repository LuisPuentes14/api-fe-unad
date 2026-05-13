using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cie_co.Infraestructure.Migrations
{
    /// <inheritdoc />
    public partial class addrelationscutomerandbusinessindocument : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_document_id_business",
                table: "document",
                column: "id_business");

            migrationBuilder.CreateIndex(
                name: "IX_document_id_client",
                table: "document",
                column: "id_client");

            migrationBuilder.AddForeignKey(
                name: "document_id_business_fkey",
                table: "document",
                column: "id_business",
                principalTable: "business",
                principalColumn: "id_business");

            migrationBuilder.AddForeignKey(
                name: "document_id_cliente_fkey",
                table: "document",
                column: "id_client",
                principalTable: "customer",
                principalColumn: "id_customer");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "document_id_business_fkey",
                table: "document");

            migrationBuilder.DropForeignKey(
                name: "document_id_cliente_fkey",
                table: "document");

            migrationBuilder.DropIndex(
                name: "IX_document_id_business",
                table: "document");

            migrationBuilder.DropIndex(
                name: "IX_document_id_client",
                table: "document");
        }
    }
}
