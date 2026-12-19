using FieldService.Domain.Jobs;
using FieldService.Domain.Sites;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FieldService.Infrastructure.Persistence.Configurations;

public class JobConfiguration : IEntityTypeConfiguration<Job>
{
    public void Configure(EntityTypeBuilder<Job> builder)
    {
        builder.ToTable("jobs", t =>
        {
            t.HasCheckConstraint("ck_jobs_requested_window", "requested_window_end > requested_window_start");
            t.HasCheckConstraint("ck_jobs_estimated_duration", "estimated_duration > interval '0'");
        });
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

        builder.ComplexProperty(j => j.RequestedWindow, window => 
        { 
            window.IsRequired();
            window.Property(w => w.Start);
            window.Property(w => w.End);
        });
    }
}