using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Cie_co.Infraestructure.Migrations
{
    /// <inheritdoc />
    public partial class addTypeOperationInvoice : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "type_operation_invoice",
                columns: table => new
                {
                    id_type_operation_invoice = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("type_operation_invoice_pkey", x => x.id_type_operation_invoice);
                });

            migrationBuilder.InsertData(
                table: "type_operation_invoice",
                columns: new[] { "id_type_operation_invoice", "code", "name" },
                values: new object[,]
                {
                    { 1L, "10", "ESTANDAR" },
                    { 2L, "09", "AIU" },
                    { 3L, "11", "MANDATOS" }
                });

            migrationBuilder.CreateIndex(
                name: "type_operation_invoice_code_name_key",
                table: "type_operation_invoice",
                columns: new[] { "code", "name" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "type_operation_invoice");
        }
    }
}
