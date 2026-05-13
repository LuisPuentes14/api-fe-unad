using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cie_co.Infraestructure.Migrations
{
    /// <inheritdoc />
    public partial class ranametabledocument : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameTable(
                name: "documnet",
                newName: "document");

            migrationBuilder.RenameIndex(
                name: "IX_documnet_id_type_document",
                table: "document",
                newName: "IX_document_id_type_document");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameTable(
                name: "document",
                newName: "documnet");

            migrationBuilder.RenameIndex(
                name: "IX_document_id_type_document",
                table: "documnet",
                newName: "IX_documnet_id_type_document");
        }
    }
}
