using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TicketsMicroService.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddUrlAndPublicIdToTicketAttachments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PublicId",
                table: "TicketAttachments",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Url",
                table: "TicketAttachments",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PublicId",
                table: "TicketAttachments");

            migrationBuilder.DropColumn(
                name: "Url",
                table: "TicketAttachments");
        }
    }
}
