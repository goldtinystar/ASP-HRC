using HRCentral.Exam.Api.Data;
using MediatR;

namespace HRCentral.Exam.Api.Comments.CreateComment
{
    public class CreateCommentHandler : IRequestHandler<CreateCommentRequest>
    {
        private readonly HrcExamDbContext _db;

        public CreateCommentHandler(HrcExamDbContext db)
        {
            _db = db;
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

            await _db.Comments.AddAsync(comment);
            await _db.SaveChangesAsync();
        }
    }
}
