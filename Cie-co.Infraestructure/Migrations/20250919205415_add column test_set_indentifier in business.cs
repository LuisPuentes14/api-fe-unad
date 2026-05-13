using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cie_co.Infraestructure.Migrations
{
    /// <inheritdoc />
    public partial class addcolumntest_set_indentifierinbusiness : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "test_set_indentifier",
                table: "business",
                type: "character varying(255)",
                maxLength: 255,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "test_set_indentifier",
                table: "business");
        }
    }
}
