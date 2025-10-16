using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Loop.Infra.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddSetorAndStatusToGestor : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "iStatus",
                table: "tb_Gestores",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "sSetor",
                table: "tb_Gestores",
                type: "character varying(256)",
                maxLength: 256,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "iStatus",
                table: "tb_Gestores");

            migrationBuilder.DropColumn(
                name: "sSetor",
                table: "tb_Gestores");
        }
    }
}
