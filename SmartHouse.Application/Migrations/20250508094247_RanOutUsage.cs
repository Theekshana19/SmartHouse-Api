using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmartHouse.Application.Migrations
{
    /// <inheritdoc />
    public partial class RanOutUsage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ItemRunOutLogs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ItemId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    QuantityBought = table.Column<double>(type: "float", nullable: false),
                    RunOutDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PredictedRunOutDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemRunOutLogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ItemRunOutLogs_Items_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Items",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ItemRunOutLogs_ItemId",
                table: "ItemRunOutLogs",
                column: "ItemId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ItemRunOutLogs");
        }
    }
}
