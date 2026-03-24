using BringTheList.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BringTheList.Infrastructure.Persistence.Configurations;

public class ProjectCollaboratorConfiguration : IEntityTypeConfiguration<ProjectCollaborator>
{
    public void Configure(EntityTypeBuilder<ProjectCollaborator> builder)
    {
        builder.ToTable("ProjectCollaborators");
        builder.HasKey(pc => new { pc.ProjectId, pc.UserId });
        builder.Property(pc => pc.Role).HasConversion<int>();
        builder.HasOne(pc => pc.User).WithMany().HasForeignKey(pc => pc.UserId).OnDelete(DeleteBehavior.Restrict);
    }
}
