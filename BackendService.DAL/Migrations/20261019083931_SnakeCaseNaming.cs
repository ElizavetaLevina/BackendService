using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BackendService.DAL.Migrations
{
    /// <inheritdoc />
    public partial class SnakeCaseNaming : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Images_Posts_PostId",
                table: "Images");

            migrationBuilder.DropForeignKey(
                name: "FK_PostsPending_Posts_PostId",
                table: "PostsPending");

            migrationBuilder.DropForeignKey(
                name: "FK_PostTags_Posts_PostsId",
                table: "PostTags");

            migrationBuilder.DropForeignKey(
                name: "FK_PostTags_Tags_TagsId",
                table: "PostTags");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Tags",
                table: "Tags");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Posts",
                table: "Posts");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Images",
                table: "Images");

            migrationBuilder.DropPrimaryKey(
                name: "PK_PostTags",
                table: "PostTags");

            migrationBuilder.DropPrimaryKey(
                name: "PK_PostsPending",
                table: "PostsPending");

            migrationBuilder.RenameTable(
                name: "Tags",
                newName: "tags");

            migrationBuilder.RenameTable(
                name: "Posts",
                newName: "posts");

            migrationBuilder.RenameTable(
                name: "Images",
                newName: "images");

            migrationBuilder.RenameTable(
                name: "PostTags",
                newName: "post_tags");

            migrationBuilder.RenameTable(
                name: "PostsPending",
                newName: "posts_pending");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "tags",
                newName: "name");

            migrationBuilder.RenameColumn(
                name: "Deleted",
                table: "tags",
                newName: "deleted");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "tags",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "DateCreate",
                table: "tags",
                newName: "date_create");

            migrationBuilder.RenameIndex(
                name: "IX_Tags_Name",
                table: "tags",
                newName: "ix_tags_name");

            migrationBuilder.RenameColumn(
                name: "Title",
                table: "posts",
                newName: "title");

            migrationBuilder.RenameColumn(
                name: "Deleted",
                table: "posts",
                newName: "deleted");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "posts",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "UserId",
                table: "posts",
                newName: "user_id");

            migrationBuilder.RenameColumn(
                name: "TextPost",
                table: "posts",
                newName: "text_post");

            migrationBuilder.RenameColumn(
                name: "PostPendingId",
                table: "posts",
                newName: "post_pending_id");

            migrationBuilder.RenameColumn(
                name: "DateUpdate",
                table: "posts",
                newName: "date_update");

            migrationBuilder.RenameColumn(
                name: "DateCreate",
                table: "posts",
                newName: "date_create");

            migrationBuilder.RenameColumn(
                name: "Deleted",
                table: "images",
                newName: "deleted");

            migrationBuilder.RenameColumn(
                name: "Data",
                table: "images",
                newName: "data");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "images",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "PostId",
                table: "images",
                newName: "post_id");

            migrationBuilder.RenameIndex(
                name: "IX_Images_PostId",
                table: "images",
                newName: "ix_images_post_id");

            migrationBuilder.RenameColumn(
                name: "TagsId",
                table: "post_tags",
                newName: "tags_id");

            migrationBuilder.RenameColumn(
                name: "PostsId",
                table: "post_tags",
                newName: "posts_id");

            migrationBuilder.RenameIndex(
                name: "IX_PostTags_TagsId",
                table: "post_tags",
                newName: "ix_post_tags_tags_id");

            migrationBuilder.RenameColumn(
                name: "Title",
                table: "posts_pending",
                newName: "title");

            migrationBuilder.RenameColumn(
                name: "Status",
                table: "posts_pending",
                newName: "status");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "posts_pending",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "UserId",
                table: "posts_pending",
                newName: "user_id");

            migrationBuilder.RenameColumn(
                name: "TextPost",
                table: "posts_pending",
                newName: "text_post");

            migrationBuilder.RenameColumn(
                name: "TagIds",
                table: "posts_pending",
                newName: "tag_ids");

            migrationBuilder.RenameColumn(
                name: "RejectionReason",
                table: "posts_pending",
                newName: "rejection_reason");

            migrationBuilder.RenameColumn(
                name: "PostId",
                table: "posts_pending",
                newName: "post_id");

            migrationBuilder.RenameColumn(
                name: "ImageIds",
                table: "posts_pending",
                newName: "image_ids");

            migrationBuilder.RenameColumn(
                name: "DateModerate",
                table: "posts_pending",
                newName: "date_moderate");

            migrationBuilder.RenameColumn(
                name: "DateCreate",
                table: "posts_pending",
                newName: "date_create");

            migrationBuilder.RenameIndex(
                name: "IX_PostsPending_PostId",
                table: "posts_pending",
                newName: "ix_posts_pending_post_id");

            migrationBuilder.AddPrimaryKey(
                name: "pk_tags",
                table: "tags",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "pk_posts",
                table: "posts",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "pk_images",
                table: "images",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "pk_post_tags",
                table: "post_tags",
                columns: new[] { "posts_id", "tags_id" });

            migrationBuilder.AddPrimaryKey(
                name: "pk_posts_pending",
                table: "posts_pending",
                column: "id");

            migrationBuilder.AddForeignKey(
                name: "fk_images_posts_post_id",
                table: "images",
                column: "post_id",
                principalTable: "posts",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_post_tags_posts_posts_id",
                table: "post_tags",
                column: "posts_id",
                principalTable: "posts",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_post_tags_tags_tags_id",
                table: "post_tags",
                column: "tags_id",
                principalTable: "tags",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_posts_pending_posts_post_id",
                table: "posts_pending",
                column: "post_id",
                principalTable: "posts",
                principalColumn: "id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_images_posts_post_id",
                table: "images");

            migrationBuilder.DropForeignKey(
                name: "fk_post_tags_posts_posts_id",
                table: "post_tags");

            migrationBuilder.DropForeignKey(
                name: "fk_post_tags_tags_tags_id",
                table: "post_tags");

            migrationBuilder.DropForeignKey(
                name: "fk_posts_pending_posts_post_id",
                table: "posts_pending");

            migrationBuilder.DropPrimaryKey(
                name: "pk_tags",
                table: "tags");

            migrationBuilder.DropPrimaryKey(
                name: "pk_posts",
                table: "posts");

            migrationBuilder.DropPrimaryKey(
                name: "pk_images",
                table: "images");

            migrationBuilder.DropPrimaryKey(
                name: "pk_posts_pending",
                table: "posts_pending");

            migrationBuilder.DropPrimaryKey(
                name: "pk_post_tags",
                table: "post_tags");

            migrationBuilder.RenameTable(
                name: "tags",
                newName: "Tags");

            migrationBuilder.RenameTable(
                name: "posts",
                newName: "Posts");

            migrationBuilder.RenameTable(
                name: "images",
                newName: "Images");

            migrationBuilder.RenameTable(
                name: "posts_pending",
                newName: "PostsPending");

            migrationBuilder.RenameTable(
                name: "post_tags",
                newName: "PostTags");

            migrationBuilder.RenameColumn(
                name: "name",
                table: "Tags",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "deleted",
                table: "Tags",
                newName: "Deleted");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "Tags",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "date_create",
                table: "Tags",
                newName: "DateCreate");

            migrationBuilder.RenameIndex(
                name: "ix_tags_name",
                table: "Tags",
                newName: "IX_Tags_Name");

            migrationBuilder.RenameColumn(
                name: "title",
                table: "Posts",
                newName: "Title");

            migrationBuilder.RenameColumn(
                name: "deleted",
                table: "Posts",
                newName: "Deleted");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "Posts",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "user_id",
                table: "Posts",
                newName: "UserId");

            migrationBuilder.RenameColumn(
                name: "text_post",
                table: "Posts",
                newName: "TextPost");

            migrationBuilder.RenameColumn(
                name: "post_pending_id",
                table: "Posts",
                newName: "PostPendingId");

            migrationBuilder.RenameColumn(
                name: "date_update",
                table: "Posts",
                newName: "DateUpdate");

            migrationBuilder.RenameColumn(
                name: "date_create",
                table: "Posts",
                newName: "DateCreate");

            migrationBuilder.RenameColumn(
                name: "deleted",
                table: "Images",
                newName: "Deleted");

            migrationBuilder.RenameColumn(
                name: "data",
                table: "Images",
                newName: "Data");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "Images",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "post_id",
                table: "Images",
                newName: "PostId");

            migrationBuilder.RenameIndex(
                name: "ix_images_post_id",
                table: "Images",
                newName: "IX_Images_PostId");

            migrationBuilder.RenameColumn(
                name: "title",
                table: "PostsPending",
                newName: "Title");

            migrationBuilder.RenameColumn(
                name: "status",
                table: "PostsPending",
                newName: "Status");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "PostsPending",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "user_id",
                table: "PostsPending",
                newName: "UserId");

            migrationBuilder.RenameColumn(
                name: "text_post",
                table: "PostsPending",
                newName: "TextPost");

            migrationBuilder.RenameColumn(
                name: "tag_ids",
                table: "PostsPending",
                newName: "TagIds");

            migrationBuilder.RenameColumn(
                name: "rejection_reason",
                table: "PostsPending",
                newName: "RejectionReason");

            migrationBuilder.RenameColumn(
                name: "post_id",
                table: "PostsPending",
                newName: "PostId");

            migrationBuilder.RenameColumn(
                name: "image_ids",
                table: "PostsPending",
                newName: "ImageIds");

            migrationBuilder.RenameColumn(
                name: "date_moderate",
                table: "PostsPending",
                newName: "DateModerate");

            migrationBuilder.RenameColumn(
                name: "date_create",
                table: "PostsPending",
                newName: "DateCreate");

            migrationBuilder.RenameIndex(
                name: "ix_posts_pending_post_id",
                table: "PostsPending",
                newName: "IX_PostsPending_PostId");

            migrationBuilder.RenameColumn(
                name: "tags_id",
                table: "PostTags",
                newName: "TagsId");

            migrationBuilder.RenameColumn(
                name: "posts_id",
                table: "PostTags",
                newName: "PostsId");

            migrationBuilder.RenameIndex(
                name: "ix_post_tags_tags_id",
                table: "PostTags",
                newName: "IX_PostTags_TagsId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Tags",
                table: "Tags",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Posts",
                table: "Posts",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Images",
                table: "Images",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_PostsPending",
                table: "PostsPending",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_PostTags",
                table: "PostTags",
                columns: new[] { "PostsId", "TagsId" });

            migrationBuilder.AddForeignKey(
                name: "FK_Images_Posts_PostId",
                table: "Images",
                column: "PostId",
                principalTable: "Posts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PostsPending_Posts_PostId",
                table: "PostsPending",
                column: "PostId",
                principalTable: "Posts",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PostTags_Posts_PostsId",
                table: "PostTags",
                column: "PostsId",
                principalTable: "Posts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PostTags_Tags_TagsId",
                table: "PostTags",
                column: "TagsId",
                principalTable: "Tags",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
