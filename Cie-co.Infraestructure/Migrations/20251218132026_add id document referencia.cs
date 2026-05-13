using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cie_co.Infraestructure.Migrations
{
    /// <inheritdoc />
    public partial class addiddocumentreferencia : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "UUID_security_algorithm",
                table: "document",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "expiration_date",
                table: "document",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "id_document_reference",
                table: "document",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_document_id_document_reference",
                table: "document",
                column: "id_document_reference");

            migrationBuilder.AddForeignKey(
                name: "document_id_document_reference_fkey",
                table: "document",
                column: "id_document_reference",
                principalTable: "document",
                principalColumn: "id_document");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "document_id_document_reference_fkey",
                table: "document");

            migrationBuilder.DropIndex(
                name: "IX_document_id_document_reference",
                table: "document");

            migrationBuilder.DropColumn(
                name: "UUID_security_algorithm",
                table: "document");

            migrationBuilder.DropColumn(
                name: "expiration_date",
                table: "document");

            migrationBuilder.DropColumn(
                name: "id_document_reference",
                table: "document");
        }
    }
}
