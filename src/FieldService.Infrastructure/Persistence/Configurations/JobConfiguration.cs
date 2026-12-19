using FieldService.Domain.Jobs;
using FieldService.Domain.Sites;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FieldService.Infrastructure.Persistence.Configurations;

public class JobConfiguration : IEntityTypeConfiguration<Job>
{
    public void Configure(EntityTypeBuilder<Job> builder)
    {
        builder.ToTable("jobs");
        builder.HasKey(j => j.Id);
        builder.Property(j => j.Status)
            .HasConversion<string>()
            .HasMaxLength(32);
        builder.Property(j => j.SiteId)
            .HasConversion(
                siteId => siteId.Value,
                value => new SiteId(value)
            );
        builder.Property(j => j.Title)
            .IsRequired()
            .HasMaxLength(200);
        builder.ComplexProperty(j => j.RequestedWindow)
            .IsRequired();
        builder.Property(j => j.EstimatedDuration);
    }
}