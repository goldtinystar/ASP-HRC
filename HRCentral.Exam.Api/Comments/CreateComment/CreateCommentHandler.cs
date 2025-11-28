using HRCentral.Exam.Api.Data;
using MediatR;
using HRCentral.Exam.Api.Storage;

namespace HRCentral.Exam.Api.Comments.CreateComment
{
    public class CreateCommentHandler : IRequestHandler<CreateCommentRequest>
    {
        private readonly HrcExamDbContext _db;
        private readonly IFileStorage _fileStorage;

        public CreateCommentHandler(HrcExamDbContext db, IFileStorage fileStorage)
        {
            _db = db;
            _fileStorage = fileStorage;
        }

        public async Task Handle(CreateCommentRequest request, CancellationToken cancellationToken)
        {
            var comment = new Comment
            {
                Author = request.Author,
                Body = request.Body,
                CreatedAt = DateTime.UtcNow,
                PostId = request.PostId
            };

            if (request.Attachment != null && request.Attachment.Length > 0)
            {
                var storagePath = await _fileStorage.SaveAsync(
                    request.Attachment.OpenReadStream(),
                    request.Attachment.FileName,
                    request.Attachment.ContentType ?? "application/octet-stream",
                    cancellationToken);

                comment.Attachments.Add(new CommentAttachment
                {
                    FileName = request.Attachment.FileName,
                    ContentType = request.Attachment.ContentType ?? "application/octet-stream",
                    StoragePath = storagePath
                });
            }

            await _db.Comments.AddAsync(comment);
            await _db.SaveChangesAsync();
        }
    }
}
