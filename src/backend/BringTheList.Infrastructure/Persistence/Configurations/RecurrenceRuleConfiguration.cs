using BringTheList.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BringTheList.Infrastructure.Persistence.Configurations;

public class RecurrenceRuleConfiguration : IEntityTypeConfiguration<RecurrenceRule>
{
    public void Configure(EntityTypeBuilder<RecurrenceRule> builder)
    {
        builder.ToTable("RecurrenceRules");
        builder.HasKey(r => r.Id);
        builder.Property(r => r.Type).HasConversion<int>();
        builder.Property(r => r.CustomRRule).HasMaxLength(500);
    }
}
