using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Cie_co.Infraestructure.Migrations
{
    /// <inheritdoc />
    public partial class addtableconcept_credit_note : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "concept_credit_note",
                columns: table => new
                {
                    id_concept_credit_note = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    description = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("concept_credit_note_pkey", x => x.id_concept_credit_note);
                });

            migrationBuilder.InsertData(
                table: "concept_credit_note",
                columns: new[] { "id_concept_credit_note", "code", "description" },
                values: new object[,]
                {
                    { 1L, "1", "Devolución de parte de los bienes; no aceptación de partes del servicio" },
                    { 2L, "2", "Anulación de factura electrónica" },
                    { 3L, "3", "Rebaja o descuento parcial o total" },
                    { 4L, "4", "Ajuste de precio" },
                    { 5L, "5", "Otros" }
                });

            migrationBuilder.CreateIndex(
                name: "concept_credit_note_code_key",
                table: "concept_credit_note",
                column: "code",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "concept_credit_note");
        }
    }
}
