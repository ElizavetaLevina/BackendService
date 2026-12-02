using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BackendService.DAL.Migrations
{
    /// <inheritdoc />
    public partial class AddPostTextLengthCheck : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddCheckConstraint(
                name: "chk_limit_post_text",
                table: "posts_pending",
                sql: "char_length(text_post) <= 200000");

            migrationBuilder.AddCheckConstraint(
                name: "chk_limit_post_text",
                table: "posts",
                sql: "char_length(text_post) <= 200000");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "chk_limit_post_text",
                table: "posts_pending");

            migrationBuilder.DropCheckConstraint(
                name: "chk_limit_post_text",
                table: "posts");
        }
    }
}
