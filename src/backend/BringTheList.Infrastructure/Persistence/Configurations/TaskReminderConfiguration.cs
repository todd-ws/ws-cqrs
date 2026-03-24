using BringTheList.Domain.Entities;
using BringTheList.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BringTheList.Infrastructure.Persistence.Configurations;

public class TaskReminderConfiguration : IEntityTypeConfiguration<TaskReminder>
{
    public void Configure(EntityTypeBuilder<TaskReminder> builder)
    {
        builder.ToTable("TaskReminders");
        builder.HasKey(r => r.Id);
        builder.Property(r => r.Type).HasConversion<int>();

        builder.OwnsOne(r => r.Location, loc =>
        {
            loc.Property(l => l.Latitude).HasColumnName("LocationLatitude");
            loc.Property(l => l.Longitude).HasColumnName("LocationLongitude");
            loc.Property(l => l.Label).HasColumnName("LocationLabel").HasMaxLength(200);
        });

        builder.HasIndex(r => new { r.IsSent, r.TriggerAt });
    }
}
