using BringTheList.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BringTheList.Infrastructure.Persistence.Configurations;

public class UserPreferencesConfiguration : IEntityTypeConfiguration<UserPreferences>
{
    public void Configure(EntityTypeBuilder<UserPreferences> builder)
    {
        builder.ToTable("UserPreferences");
        builder.HasKey(u => u.Id);
        builder.Property(u => u.Theme).HasMaxLength(20).HasDefaultValue("system");
        builder.Property(u => u.NotificationSettings).HasColumnType("nvarchar(max)");
        builder.HasOne(u => u.User).WithOne().HasForeignKey<UserPreferences>(u => u.UserId).OnDelete(DeleteBehavior.Cascade);
        builder.HasIndex(u => u.UserId).IsUnique();
    }
}
