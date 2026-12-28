using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AzposAdminApi.Migrations
{
    /// <inheritdoc />
    public partial class AddTenantSubscriptionTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TenantSubscription",
                columns: table => new
                {
                    TenantSubscriptionId = table.Column<string>(type: "text", nullable: false),
                    TenantId = table.Column<string>(type: "text", nullable: false),
                    SubscriptionPlanId = table.Column<string>(type: "text", nullable: false),
                    MasaAktif = table.Column<int>(type: "integer", nullable: false),
                    ActiveFromDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ActiveUntilDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    Deskripsi = table.Column<string>(type: "text", nullable: true),
                    RecordStatus = table.Column<string>(type: "text", nullable: false),
                    CreatedTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ModifiedTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: false),
                    ModifiedBy = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TenantSubscription", x => x.TenantSubscriptionId);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TenantSubscription");
        }
    }
}
