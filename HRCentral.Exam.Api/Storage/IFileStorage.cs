namespace HRCentral.Exam.Api.Storage
{
    public interface IFileStorage
    {
        Task<string> SaveAsync(Stream file, string fileName, string contentType, CancellationToken ct);
        Task<Stream> OpenReadAsync(string storagePath, CancellationToken ct);
    }
}
