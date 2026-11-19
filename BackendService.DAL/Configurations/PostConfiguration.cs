using BackendService.DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BackendService.DAL.Configurations
{
    public class PostConfiguration : IEntityTypeConfiguration<PostEntity>
    {
        public void Configure(EntityTypeBuilder<PostEntity> builder)
        {
            builder.HasKey(c => c.Id);
            
            builder.ToTable("posts", c => c.HasCheckConstraint("chk_limit_post_text", "char_length(text_post) <= 200000"));

            builder
                .HasMany(c => c.Tags)
                .WithMany(c => c.Posts)
                .UsingEntity("PostTags");

            builder
                .HasOne(c => c.PendingVersion)
                .WithOne()
                .HasForeignKey<PostPendingEntity>(c => c.PostId);

            builder.Property(c => c.DateCreate).HasColumnType("timestamp without time zone");
            builder.Property(c => c.DateUpdate).HasColumnType("timestamp without time zone");

            builder.HasIndex(c => c.UserId);
            builder.HasIndex(c => c.Id).HasFilter("deleted = false");
        }
    }
}
