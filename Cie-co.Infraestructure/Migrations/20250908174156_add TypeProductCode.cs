using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Cie_co.Infraestructure.Migrations
{
    /// <inheritdoc />
    public partial class addTypeProductCode : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "total_price",
                table: "invoice_detail",
                type: "numeric(10,2)",
                precision: 10,
                scale: 2,
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "numeric(10,2)",
                oldPrecision: 10,
                oldScale: 2,
                oldNullable: true);

            migrationBuilder.AddColumn<long>(
                name: "id_type_product_code",
                table: "invoice_detail",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.CreateTable(
                name: "type_product_code",
                columns: table => new
                {
                    id_type_product_code = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    identifier = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("type_product_code_pkey", x => x.id_type_product_code);
                });

            migrationBuilder.InsertData(
                table: "type_product_code",
                columns: new[] { "id_type_product_code", "code", "identifier", "name" },
                values: new object[,]
                {
                    { 1L, "10", "001", "UNSPSC" },
                    { 2L, "9", "010", "GTIN" },
                    { 3L, "195", "020", "Partida Arancelarias" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_invoice_detail_id_type_product_code",
                table: "invoice_detail",
                column: "id_type_product_code");

            migrationBuilder.AddForeignKey(
                name: "invoice_detail_id_type_product_code_fkey",
                table: "invoice_detail",
                column: "id_type_product_code",
                principalTable: "type_product_code",
                principalColumn: "id_type_product_code",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "invoice_detail_id_type_product_code_fkey",
                table: "invoice_detail");

            migrationBuilder.DropTable(
                name: "type_product_code");

            migrationBuilder.DropIndex(
                name: "IX_invoice_detail_id_type_product_code",
                table: "invoice_detail");

            migrationBuilder.DropColumn(
                name: "id_type_product_code",
                table: "invoice_detail");

            migrationBuilder.AlterColumn<decimal>(
                name: "total_price",
                table: "invoice_detail",
                type: "numeric(10,2)",
                precision: 10,
                scale: 2,
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "numeric(10,2)",
                oldPrecision: 10,
                oldScale: 2);
        }
    }
}
