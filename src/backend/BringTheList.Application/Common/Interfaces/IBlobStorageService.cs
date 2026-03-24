namespace BringTheList.Application.Common.Interfaces;

public interface IBlobStorageService
{
    Task<string> UploadAsync(string containerName, string fileName, Stream content, string contentType, CancellationToken cancellationToken = default);
    Task DeleteAsync(string containerName, string fileName, CancellationToken cancellationToken = default);
}
