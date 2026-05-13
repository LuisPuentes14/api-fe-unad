using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Cie_co.Infraestructure.Migrations
{
    /// <inheritdoc />
    public partial class Addtabletype_currency : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "type_currency",
                columns: table => new
                {
                    id_type_currency = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("type_currency_pkey", x => x.id_type_currency);
                });

            migrationBuilder.InsertData(
                table: "type_currency",
                columns: new[] { "id_type_currency", "code", "name" },
                values: new object[,]
                {
                    { 1L, "COP", "PESO COLOMBIANO" },
                    { 2L, "USD", "DOLAR" },
                    { 3L, "EUR", "EURO" }
                });

            migrationBuilder.CreateIndex(
                name: "type_currency_code_name_key",
                table: "type_currency",
                columns: new[] { "code", "name" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "type_currency");
        }
    }
}
