using MiniBlog.Core.Interfaces;

namespace MiniBlog.Infrastructure.Services;

public class NoOpBlobStorageService : IBlobStorageService
{
    public Task<string> UploadAsync(Stream fileStream, string fileName, string contentType)
    {
        return Task.FromResult(string.Empty);
    }

    public Task DeleteAsync(string blobUrl)
    {
        return Task.CompletedTask;
    }
}
