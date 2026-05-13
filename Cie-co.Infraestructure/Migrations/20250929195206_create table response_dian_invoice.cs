using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Cie_co.Infraestructure.Migrations
{
    /// <inheritdoc />
    public partial class createtableresponse_dian_invoice : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "response_dian_invoice",
                columns: table => new
                {
                    id_response_dian_invoice = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    id_invoice = table.Column<long>(type: "bigint", nullable: false),
                    dian_response = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("response_dian_invoice_pkey", x => x.id_response_dian_invoice);
                    table.ForeignKey(
                        name: "response_dian_invoice_id_invoice_fkey",
                        column: x => x.id_invoice,
                        principalTable: "invoice",
                        principalColumn: "id_invoice",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_response_dian_invoice_id_invoice",
                table: "response_dian_invoice",
                column: "id_invoice");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "response_dian_invoice");
        }
    }
}
