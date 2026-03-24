using BringTheList.SharedKernel;

namespace BringTheList.Domain.Entities;

public class TaskAttachment : Entity
{
    private TaskAttachment() { }

    public string FileName { get; private set; } = null!;
    public string BlobUrl { get; private set; } = null!;
    public string ContentType { get; private set; } = null!;
    public long Size { get; private set; }
    public Guid TodoTaskId { get; private set; }
    public TodoTask TodoTask { get; private set; } = null!;
    public DateTime UploadedAt { get; private set; }

    public static TaskAttachment Create(string fileName, string blobUrl, string contentType, long size, Guid todoTaskId)
    {
        return new TaskAttachment
        {
            FileName = fileName, BlobUrl = blobUrl, ContentType = contentType,
            Size = size, TodoTaskId = todoTaskId, UploadedAt = DateTime.UtcNow
        };
    }
}
