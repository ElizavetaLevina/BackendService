using BackendService.DAL.Configurations;
using Microsoft.EntityFrameworkCore;

namespace BackendService.DAL.Models
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
    {
        public DbSet<PostEntity> Posts { get; set; }
        public DbSet<TagEntity> Tags { get; set; }
        public DbSet<ImageEntity> Images { get; set; }
        public DbSet<PostPendingEntity> PostsPending { get; set; }
        public DbSet<ProcessedMessageEntity> ProcessedMessages { get; set; }
        public DbSet<CommentEntity> Comments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfiguration(new PostConfiguration());
            modelBuilder.ApplyConfiguration(new TagConfiguration());
            modelBuilder.ApplyConfiguration(new ImageConfiguration());
            modelBuilder.ApplyConfiguration(new PostPendingConfiguration());
            modelBuilder.ApplyConfiguration(new ProcessedMessageConfiguration());
            modelBuilder.ApplyConfiguration(new CommentConfiguration());
        }
    }
}
