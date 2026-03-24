using BringTheList.Domain.Enums;
using BringTheList.Domain.Events;
using BringTheList.Domain.ValueObjects;
using BringTheList.SharedKernel;
using BringTheList.SharedKernel.Abstractions;

namespace BringTheList.Domain.Entities;

public class TodoTask : AggregateRoot, IAuditableEntity, ISoftDeletable
{
    private readonly List<Subtask> _subtasks = [];
    private readonly List<TaskTag> _tags = [];
    private readonly List<TaskComment> _comments = [];
    private readonly List<TaskAttachment> _attachments = [];
    private readonly List<TaskReminder> _reminders = [];
    private readonly List<TaskActivity> _activities = [];

    private TodoTask() { }

    public string Title { get; private set; } = null!;
    public string? Description { get; private set; }
    public DueDate? DueDate { get; private set; }
    public Priority Priority { get; private set; }
    public TodoTaskStatus Status { get; private set; }
    public int SortOrder { get; private set; }
    public TimeEstimate? EstimatedTime { get; private set; }
    public bool IsImportant { get; private set; }
    public bool IsMyDay { get; private set; }
    public Guid? ProjectId { get; private set; }
    public Guid? SectionId { get; private set; }
    public Guid? AssignedToUserId { get; private set; }
    public Guid? RecurrenceRuleId { get; private set; }
    public Guid OwnerId { get; private set; }

    // Navigation properties
    public Project? Project { get; private set; }
    public Section? Section { get; private set; }
    public RecurrenceRule? RecurrenceRule { get; private set; }
    public UserProfile Owner { get; private set; } = null!;
    public UserProfile? AssignedTo { get; private set; }

    public IReadOnlyCollection<Subtask> Subtasks => _subtasks.AsReadOnly();
    public IReadOnlyCollection<TaskTag> Tags => _tags.AsReadOnly();
    public IReadOnlyCollection<TaskComment> Comments => _comments.AsReadOnly();
    public IReadOnlyCollection<TaskAttachment> Attachments => _attachments.AsReadOnly();
    public IReadOnlyCollection<TaskReminder> Reminders => _reminders.AsReadOnly();
    public IReadOnlyCollection<TaskActivity> Activities => _activities.AsReadOnly();

    // IAuditableEntity
    public DateTime CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }

    // ISoftDeletable
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }
    public string? DeletedBy { get; set; }

    public static TodoTask Create(string title, Guid ownerId, Priority priority = Priority.None, string? description = null)
    {
        var task = new TodoTask
        {
            Title = title,
            Description = description,
            Priority = priority,
            Status = TodoTaskStatus.Active,
            OwnerId = ownerId
        };
        task.RaiseDomainEvent(new TaskCreatedEvent(task.Id, ownerId));
        return task;
    }

    public void Update(string title, string? description, Priority priority)
    {
        Title = title;
        Description = description;
        Priority = priority;
    }

    public void SetDueDate(DueDate? dueDate) => DueDate = dueDate;
    public void SetEstimatedTime(TimeEstimate? estimate) => EstimatedTime = estimate;
    public void SetSortOrder(int sortOrder) => SortOrder = sortOrder;
    public void ToggleImportant() => IsImportant = !IsImportant;
    public void ToggleMyDay() => IsMyDay = !IsMyDay;
    public void MoveToProject(Guid? projectId, Guid? sectionId = null) { ProjectId = projectId; SectionId = sectionId; }

    public void Complete(Guid userId)
    {
        if (Status == TodoTaskStatus.Completed) return;
        Status = TodoTaskStatus.Completed;
        RaiseDomainEvent(new TaskCompletedEvent(Id, userId));
    }

    public void Reopen()
    {
        if (Status != TodoTaskStatus.Completed) return;
        Status = TodoTaskStatus.Active;
    }

    public void Archive() => Status = TodoTaskStatus.Archived;

    public void AssignTo(Guid? userId, Guid assignedByUserId)
    {
        AssignedToUserId = userId;
        if (userId.HasValue)
            RaiseDomainEvent(new TaskAssignedEvent(Id, userId.Value, assignedByUserId));
    }

    public Subtask AddSubtask(string title)
    {
        var subtask = Subtask.Create(title, Id, _subtasks.Count);
        _subtasks.Add(subtask);
        return subtask;
    }

    public TaskComment AddComment(string content, Guid userId)
    {
        var comment = TaskComment.Create(content, userId, Id);
        _comments.Add(comment);
        RaiseDomainEvent(new TaskCommentAddedEvent(Id, comment.Id, userId));
        return comment;
    }

    public void SetRecurrenceRule(Guid? ruleId) => RecurrenceRuleId = ruleId;
}
