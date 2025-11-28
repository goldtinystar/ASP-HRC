using Microsoft.Extensions.Configuration;

namespace HRCentral.Exam.Api.Storage
{
    public class LocalFileStorage : IFileStorage
    {
        private readonly string _root;

        public LocalFileStorage(IWebHostEnvironment env)
        {
            _root = Path.Combine(env.ContentRootPath, "attachments");
            Directory.CreateDirectory(_root);
        }

        public async Task<string> SaveAsync(Stream file, string fileName, string contentType, CancellationToken ct)
        {
            var uniqueName = $"{Guid.NewGuid()}_{Path.GetFileName(fileName)}";
            var fullPath = Path.Combine(_root, uniqueName);

            await using var fs = new FileStream(fullPath, FileMode.Create, FileAccess.Write, FileShare.None);
            await file.CopyToAsync(fs, ct);

            return uniqueName;
        }

        public Task<Stream> OpenReadAsync(string storagePath, CancellationToken ct)
        {
            var fullPath = Path.Combine(_root, storagePath);
            Stream stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.Read);
            return Task.FromResult(stream);
        }
    }
}
