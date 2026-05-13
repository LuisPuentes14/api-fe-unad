using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Cie_co.Infraestructure.Migrations
{
    /// <inheritdoc />
    public partial class updatetableinvoice_detail : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "Id_type_code_actual_price",
                table: "invoice_detail",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "actual_unit_price",
                table: "invoice_detail",
                type: "numeric(10,2)",
                precision: 10,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "annotation",
                table: "invoice_detail",
                type: "character varying(255)",
                maxLength: 255,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "nit_mandante",
                table: "invoice_detail",
                type: "character varying(255)",
                maxLength: 255,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "type_code_actual_price",
                columns: table => new
                {
                    id_type_code_actual_price = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("type_code_actual_price_pkey", x => x.id_type_code_actual_price);
                });

            migrationBuilder.InsertData(
                table: "type_code_actual_price",
                columns: new[] { "id_type_code_actual_price", "code", "name" },
                values: new object[,]
                {
                    { 1L, "01", "Valor comercial" },
                    { 2L, "02", "Valor en inventario" },
                    { 3L, "03", "Otros" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_invoice_detail_Id_type_code_actual_price",
                table: "invoice_detail",
                column: "Id_type_code_actual_price");

            migrationBuilder.AddForeignKey(
                name: "invoice_detail_id_type_code_actual_price_fkey",
                table: "invoice_detail",
                column: "Id_type_code_actual_price",
                principalTable: "type_code_actual_price",
                principalColumn: "id_type_code_actual_price");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "invoice_detail_id_type_code_actual_price_fkey",
                table: "invoice_detail");

            migrationBuilder.DropTable(
                name: "type_code_actual_price");

            migrationBuilder.DropIndex(
                name: "IX_invoice_detail_Id_type_code_actual_price",
                table: "invoice_detail");

            migrationBuilder.DropColumn(
                name: "Id_type_code_actual_price",
                table: "invoice_detail");

            migrationBuilder.DropColumn(
                name: "actual_unit_price",
                table: "invoice_detail");

            migrationBuilder.DropColumn(
                name: "annotation",
                table: "invoice_detail");

            migrationBuilder.DropColumn(
                name: "nit_mandante",
                table: "invoice_detail");
        }
    }
}
