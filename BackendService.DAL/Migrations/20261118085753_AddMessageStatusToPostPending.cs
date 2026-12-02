using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BackendService.DAL.Migrations
{
    /// <inheritdoc />
    public partial class AddMessageStatusToPostPending : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "message_status",
                table: "posts_pending",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "message_status",
                table: "posts_pending");
        }
    }
}
