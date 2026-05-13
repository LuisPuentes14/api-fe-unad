using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Cie_co.Infraestructure.Migrations
{
    /// <inheritdoc />
    public partial class addtabledeliveycondition : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "delivery_condition",
                columns: table => new
                {
                    id_delivery_condition = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("delivery_condition_pkey", x => x.id_delivery_condition);
                });

            migrationBuilder.InsertData(
                table: "delivery_condition",
                columns: new[] { "id_delivery_condition", "code", "name" },
                values: new object[,]
                {
                    { 1L, "CFR", "Costo y flete" },
                    { 2L, "CIF", "Costo, flete y seguro" },
                    { 3L, "CIP", "Transporte y seguro pagado" },
                    { 4L, "CPT", "Transporte pagado" },
                    { 5L, "DAP", "Entregado en determinado lugar" },
                    { 6L, "DAT", "Entregado en terminal" },
                    { 7L, "DDP", "Entregado con aranceles pagados" },
                    { 8L, "EXW", "EEn tienda" },
                    { 9L, "FAS", "Gratis junto al barco" },
                    { 10L, "FCA", "Transportista gratuito" },
                    { 11L, "FOB", "Gratuito a bordo" }
                });

            migrationBuilder.CreateIndex(
                name: "delivery_condition_code_name_key",
                table: "delivery_condition",
                columns: new[] { "code", "name" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "delivery_condition");
        }
    }
}
