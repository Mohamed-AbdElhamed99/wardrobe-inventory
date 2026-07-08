using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WardrobeInventory.Migrations
{
    /// <inheritdoc />
    public partial class SyncClothesModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ImagePath",
                table: "Clothes",
                type: "TEXT",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImagePath",
                table: "Clothes");
        }
    }
}
