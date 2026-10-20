using BackendService.DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BackendService.DAL.Configurations
{
	public class ProcessedMessageConfiguration : IEntityTypeConfiguration<ProcessedMessage>
	{
		public void Configure(EntityTypeBuilder<ProcessedMessage> builder)
		{
			builder.HasKey(c => c.MessageId);
            
            builder.HasIndex(c => c.ProcessedAt);
		}
	}
}