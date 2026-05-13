using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Cie_co.Infraestructure.Migrations
{
    /// <inheritdoc />
    public partial class addtableinvoice_pdf : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "invoice_pdf",
                columns: table => new
                {
                    id_invoice_pdf = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    id_invoice = table.Column<long>(type: "bigint", nullable: false),
                    pdf_bytes = table.Column<byte[]>(type: "bytea", nullable: true),
                    create_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("invoice_pdf_pkey", x => x.id_invoice_pdf);
                    table.ForeignKey(
                        name: "invoice_pdf_id_invoice_fkey",
                        column: x => x.id_invoice,
                        principalTable: "invoice",
                        principalColumn: "id_invoice",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_invoice_pdf_id_invoice",
                table: "invoice_pdf",
                column: "id_invoice");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "invoice_pdf");
        }
    }
}
