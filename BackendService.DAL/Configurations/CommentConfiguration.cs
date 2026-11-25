using BackendService.DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BackendService.DAL.Configurations
{
    public class CommentConfiguration : IEntityTypeConfiguration<CommentEntity>
    {
        public void Configure(EntityTypeBuilder<CommentEntity> builder)
        {
            builder.HasKey(c => c.Id);

            builder
                .HasOne(c => c.Post)
                .WithMany()
                .HasForeignKey(c => c.PostId)
                .OnDelete(DeleteBehavior.Restrict);

            builder
                .HasOne(c => c.ParentComment)
                .WithMany(c => c.Replies)
                .HasForeignKey(c => c.ParentCommentId)
                .HasPrincipalKey(c => c.CommentId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(c => c.CommentId).IsUnique();
            builder.HasIndex(c => c.MessageId).IsUnique();

            builder.Property(c => c.CreatedAt).HasColumnType("timestamp with time zone");
            builder.Property(c => c.UpdatedAt).HasColumnType("timestamp with time zone");

            builder.HasIndex(c => c.PostId);
        }
    }
}