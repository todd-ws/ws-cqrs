using BringTheList.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BringTheList.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<TodoTask> Tasks { get; }
    DbSet<Subtask> Subtasks { get; }
    DbSet<Project> Projects { get; }
    DbSet<Section> Sections { get; }
    DbSet<Tag> Tags { get; }
    DbSet<TaskTag> TaskTags { get; }
    DbSet<TaskComment> TaskComments { get; }
    DbSet<TaskAttachment> TaskAttachments { get; }
    DbSet<TaskReminder> TaskReminders { get; }
    DbSet<TaskActivity> TaskActivities { get; }
    DbSet<RecurrenceRule> RecurrenceRules { get; }
    DbSet<TaskTemplate> TaskTemplates { get; }
    DbSet<UserProfile> UserProfiles { get; }
    DbSet<UserPreferences> UserPreferences { get; }
    DbSet<ProjectCollaborator> ProjectCollaborators { get; }
    DbSet<BlogPost> BlogPosts { get; }
    DbSet<BlogCategory> BlogCategories { get; }
    DbSet<BlogTag> BlogTags { get; }
    DbSet<BlogPostTag> BlogPostTags { get; }
    DbSet<BlogComment> BlogComments { get; }
    DbSet<Filter> Filters { get; }
    DbSet<Notification> Notifications { get; }
    DbSet<SystemSetting> SystemSettings { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
