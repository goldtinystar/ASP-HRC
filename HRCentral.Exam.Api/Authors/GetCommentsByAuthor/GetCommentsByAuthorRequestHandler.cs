using HRCentral.Exam.Api.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HRCentral.Exam.Api.Authors.GetPostsByAuthor
{
    public class GetCommentsByAuthorRequestHandler : IRequestHandler<GetCommentsByAuthorRequest, GetCommentsByAuthorResponse>
    {
        private readonly HrcExamDbContext _db;

        public GetCommentsByAuthorRequestHandler(HrcExamDbContext db)
        {
            _db = db;
        }

        public async Task<GetCommentsByAuthorResponse> Handle(GetCommentsByAuthorRequest request, CancellationToken cancellationToken)
        {
            var comments = _db.Comments.Where(c => c.Author == request.Name);

            var response = new GetCommentsByAuthorResponse
            {
                Comments = await comments.OrderByDescending(c => c.CreatedAt).Take(10).Select(c => new Comment 
                {
                    Author = c.Author,
                    Body = c.Body,
                    CreatedAt = c.CreatedAt,
                    PostId = c.Id,
                    Id = c.PostId
                }).ToListAsync()
            };

            return response;
        }
    }
}
