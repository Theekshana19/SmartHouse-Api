using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmartHouse.Application.Migrations
{
    /// <inheritdoc />
    public partial class QuantityColchange2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<float>(
                name: "QuantityBought",
                table: "ItemRunOutLogs",
                type: "real",
                nullable: false,
                oldClrType: typeof(double),
                oldType: "float");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<double>(
                name: "QuantityBought",
                table: "ItemRunOutLogs",
                type: "float",
                nullable: false,
                oldClrType: typeof(float),
                oldType: "real");
        }
    }
}
