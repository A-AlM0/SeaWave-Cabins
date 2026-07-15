using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmartBeachCabins.Migrations
{
    /// <inheritdoc />
    public partial class AddLocationUrlToCabin : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "LocationUrl",
                table: "Cabins",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LocationUrl",
                table: "Cabins");
        }
    }
}
