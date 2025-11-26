using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Alruswa.WebApp.Migrations
{
    /// <inheritdoc />
    public partial class AddPorts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "PortId",
                table: "Shipments",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PortId",
                table: "Invoices",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Ports",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Name = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    NameEn = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    PortCode = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Country = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    CreatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    RowVersion = table.Column<DateTime>(type: "timestamp(6)", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ports", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_Shipments_PortId",
                table: "Shipments",
                column: "PortId");

            migrationBuilder.CreateIndex(
                name: "IX_Invoices_PortId",
                table: "Invoices",
                column: "PortId");

            migrationBuilder.CreateIndex(
                name: "IX_Ports_Name",
                table: "Ports",
                column: "Name",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Invoices_Ports_PortId",
                table: "Invoices",
                column: "PortId",
                principalTable: "Ports",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Shipments_Ports_PortId",
                table: "Shipments",
                column: "PortId",
                principalTable: "Ports",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Invoices_Ports_PortId",
                table: "Invoices");

            migrationBuilder.DropForeignKey(
                name: "FK_Shipments_Ports_PortId",
                table: "Shipments");

            migrationBuilder.DropTable(
                name: "Ports");

            migrationBuilder.DropIndex(
                name: "IX_Shipments_PortId",
                table: "Shipments");

            migrationBuilder.DropIndex(
                name: "IX_Invoices_PortId",
                table: "Invoices");

            migrationBuilder.DropColumn(
                name: "PortId",
                table: "Shipments");

            migrationBuilder.DropColumn(
                name: "PortId",
                table: "Invoices");
        }
    }
}
