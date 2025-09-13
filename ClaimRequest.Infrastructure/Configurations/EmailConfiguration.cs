using ClaimRequest.Domain.EmailTemplates;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClaimRequest.Infrastructure.Configurations;


public class EmailTemplateConfiguration : IEntityTypeConfiguration<EmailTemplate>
{
    public void Configure(EntityTypeBuilder<EmailTemplate> builder)
    {
        builder.HasKey(e => e.Id);

        builder.Property(e => e.Content).IsRequired().HasColumnType("text");
        builder.Property(e => e.Header).IsRequired().HasColumnType("text");
        builder.Property(e => e.MainContent).IsRequired().HasColumnType("text");

     
    }
}