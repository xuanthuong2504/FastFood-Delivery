using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FastFood.DAL.Migrations
{
    /// <inheritdoc />
    public partial class iddroneorder : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Drones_Orders_CurrentOrderId",
                table: "Drones");

            migrationBuilder.DropIndex(
                name: "IX_Drones_CurrentOrderId",
                table: "Drones");

            migrationBuilder.AddColumn<int>(
                name: "DroneId",
                table: "Orders",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Orders_DroneId",
                table: "Orders",
                column: "DroneId",
                unique: true,
                filter: "[DroneId] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_Orders_Drones_DroneId",
                table: "Orders",
                column: "DroneId",
                principalTable: "Drones",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Orders_Drones_DroneId",
                table: "Orders");

            migrationBuilder.DropIndex(
                name: "IX_Orders_DroneId",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "DroneId",
                table: "Orders");

            migrationBuilder.CreateIndex(
                name: "IX_Drones_CurrentOrderId",
                table: "Drones",
                column: "CurrentOrderId");

            migrationBuilder.AddForeignKey(
                name: "FK_Drones_Orders_CurrentOrderId",
                table: "Drones",
                column: "CurrentOrderId",
                principalTable: "Orders",
                principalColumn: "OrderId");
        }
    }
}
