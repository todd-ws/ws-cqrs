using BringTheList.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BringTheList.Infrastructure.Persistence.Configurations;

public class SystemSettingConfiguration : IEntityTypeConfiguration<SystemSetting>
{
    public void Configure(EntityTypeBuilder<SystemSetting> builder)
    {
        builder.ToTable("SystemSettings");
        builder.HasKey(s => s.Id);
        builder.Property(s => s.Key).HasMaxLength(100).IsRequired();
        builder.Property(s => s.Value).HasColumnType("nvarchar(max)").IsRequired();
        builder.Property(s => s.Description).HasMaxLength(500);
        builder.Property(s => s.LastModifiedBy).HasMaxLength(200);
        builder.HasIndex(s => s.Key).IsUnique();
    }
}
