using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cie_co.Infraestructure.Migrations
{
    /// <inheritdoc />
    public partial class writefkdocument : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "id_concept_credit_note",
                table: "document",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_document_id_concept_credit_note",
                table: "document",
                column: "id_concept_credit_note");

            migrationBuilder.AddForeignKey(
                name: "document_id_concept_credit_note_fkey",
                table: "document",
                column: "id_concept_credit_note",
                principalTable: "concept_credit_note",
                principalColumn: "id_concept_credit_note");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "document_id_concept_credit_note_fkey",
                table: "document");

            migrationBuilder.DropIndex(
                name: "IX_document_id_concept_credit_note",
                table: "document");

            migrationBuilder.DropColumn(
                name: "id_concept_credit_note",
                table: "document");
        }
    }
}
