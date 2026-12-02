using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BackendService.DAL.Migrations
{
    /// <inheritdoc />
    public partial class CommentParentFkToCommentId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_comments_comments_parent_comment_id",
                table: "comments");

            migrationBuilder.AddUniqueConstraint(
                name: "ak_comments_comment_id",
                table: "comments",
                column: "comment_id");

            migrationBuilder.AddForeignKey(
                name: "fk_comments_comments_parent_comment_id",
                table: "comments",
                column: "parent_comment_id",
                principalTable: "comments",
                principalColumn: "comment_id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_comments_comments_parent_comment_id",
                table: "comments");

            migrationBuilder.DropUniqueConstraint(
                name: "ak_comments_comment_id",
                table: "comments");

            migrationBuilder.AddForeignKey(
                name: "fk_comments_comments_parent_comment_id",
                table: "comments",
                column: "parent_comment_id",
                principalTable: "comments",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
