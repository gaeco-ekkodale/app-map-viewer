using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Gaeco.MapViewer.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class MarkerValueProperties : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "description_property",
                table: "buildinglocation",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "latitude_property",
                table: "buildinglocation",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "longitude_property",
                table: "buildinglocation",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "name_from_address",
                table: "buildinglocation",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "name_property",
                table: "buildinglocation",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "type_property",
                table: "buildinglocation",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "description_property",
                table: "buildinglocation");

            migrationBuilder.DropColumn(
                name: "latitude_property",
                table: "buildinglocation");

            migrationBuilder.DropColumn(
                name: "longitude_property",
                table: "buildinglocation");

            migrationBuilder.DropColumn(
                name: "name_from_address",
                table: "buildinglocation");

            migrationBuilder.DropColumn(
                name: "name_property",
                table: "buildinglocation");

            migrationBuilder.DropColumn(
                name: "type_property",
                table: "buildinglocation");
        }
    }
}
