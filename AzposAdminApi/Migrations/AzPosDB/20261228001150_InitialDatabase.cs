using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AzposAdminApi.Migrations.AzPosDB
{
    /// <inheritdoc />
    public partial class InitialDatabase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DetailWilayah",
                table: "Pelanggan");

            migrationBuilder.DropColumn(
                name: "NamaSales",
                table: "Pelanggan");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DetailWilayah",
                table: "Pelanggan",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NamaSales",
                table: "Pelanggan",
                type: "text",
                nullable: true);
        }
    }
}
