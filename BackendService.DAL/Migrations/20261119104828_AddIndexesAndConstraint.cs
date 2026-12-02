using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BackendService.DAL.Migrations
{
    /// <inheritdoc />
    public partial class AddIndexesAndConstraint : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_tags_name",
                table: "tags");

            migrationBuilder.CreateIndex(
                name: "ix_tags_name",
                table: "tags",
                column: "name",
                unique: true,
                filter: "deleted = false");

            migrationBuilder.AddCheckConstraint(
                name: "chk_limit_tag_name",
                table: "tags",
                sql: "char_length(name) <= 100");

            migrationBuilder.CreateIndex(
                name: "ix_posts_pending_message_status",
                table: "posts_pending",
                column: "message_status");

            migrationBuilder.CreateIndex(
                name: "ix_posts_id",
                table: "posts",
                column: "id",
                filter: "deleted = false");

            migrationBuilder.CreateIndex(
                name: "ix_posts_user_id",
                table: "posts",
                column: "user_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_tags_name",
                table: "tags");

            migrationBuilder.DropCheckConstraint(
                name: "chk_limit_tag_name",
                table: "tags");

            migrationBuilder.DropIndex(
                name: "ix_posts_pending_message_status",
                table: "posts_pending");

            migrationBuilder.DropIndex(
                name: "ix_posts_id",
                table: "posts");

            migrationBuilder.DropIndex(
                name: "ix_posts_user_id",
                table: "posts");

            migrationBuilder.CreateIndex(
                name: "ix_tags_name",
                table: "tags",
                column: "name",
                unique: true);
        }
    }
}
