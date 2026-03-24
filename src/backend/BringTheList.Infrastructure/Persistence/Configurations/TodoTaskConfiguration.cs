using BringTheList.Domain.Entities;
using BringTheList.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BringTheList.Infrastructure.Persistence.Configurations;

public class TodoTaskConfiguration : IEntityTypeConfiguration<TodoTask>
{
    public void Configure(EntityTypeBuilder<TodoTask> builder)
    {
        builder.ToTable("Tasks");
        builder.HasKey(t => t.Id);

        builder.Property(t => t.Title).HasMaxLength(500).IsRequired();
        builder.Property(t => t.Description).HasMaxLength(4000);
        builder.Property(t => t.Priority).HasConversion<int>();
        builder.Property(t => t.Status).HasConversion<int>();

        builder.OwnsOne(t => t.DueDate, dd =>
        {
            dd.Property(d => d.Date).HasColumnName("DueDate");
            dd.Property(d => d.HasTime).HasColumnName("DueDateHasTime");
        });

        builder.OwnsOne(t => t.EstimatedTime, et =>
        {
            et.Property(e => e.Minutes).HasColumnName("EstimatedMinutes");
        });

        builder.HasOne(t => t.Owner).WithMany().HasForeignKey(t => t.OwnerId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(t => t.AssignedTo).WithMany().HasForeignKey(t => t.AssignedToUserId).OnDelete(DeleteBehavior.SetNull);
        builder.HasOne(t => t.Project).WithMany(p => p.Tasks).HasForeignKey(t => t.ProjectId).OnDelete(DeleteBehavior.SetNull);
        builder.HasOne(t => t.Section).WithMany(s => s.Tasks).HasForeignKey(t => t.SectionId).OnDelete(DeleteBehavior.SetNull);
        builder.HasOne(t => t.RecurrenceRule).WithMany().HasForeignKey(t => t.RecurrenceRuleId).OnDelete(DeleteBehavior.SetNull);

        builder.HasMany(t => t.Subtasks).WithOne(s => s.TodoTask).HasForeignKey(s => s.TodoTaskId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(t => t.Tags).WithOne(tt => tt.TodoTask).HasForeignKey(tt => tt.TodoTaskId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(t => t.Comments).WithOne(c => c.TodoTask).HasForeignKey(c => c.TodoTaskId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(t => t.Attachments).WithOne(a => a.TodoTask).HasForeignKey(a => a.TodoTaskId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(t => t.Reminders).WithOne(r => r.TodoTask).HasForeignKey(r => r.TodoTaskId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(t => t.Activities).WithOne(a => a.TodoTask).HasForeignKey(a => a.TodoTaskId).OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(t => t.OwnerId);
        builder.HasIndex(t => new { t.OwnerId, t.Status });
        builder.HasIndex(t => t.ProjectId);

        builder.HasQueryFilter(t => !t.IsDeleted);

        builder.Ignore(t => t.DomainEvents);
    }
}
