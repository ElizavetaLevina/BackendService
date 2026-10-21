using BackendService.DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BackendService.DAL.Configurations
{
	public class ProcessedMessageConfiguration : IEntityTypeConfiguration<ProcessedMessageEntity>
	{
		public void Configure(EntityTypeBuilder<ProcessedMessageEntity> builder)
		{
			builder.HasKey(c => c.MessageId);
            
            builder.HasIndex(c => c.ProcessedAt);
		}
	}
}