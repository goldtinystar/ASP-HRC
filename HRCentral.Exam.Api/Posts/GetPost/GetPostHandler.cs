using HRCentral.Exam.Api.Data;
using MediatR;

namespace HRCentral.Exam.Api.Posts.GetPost
{
    public class GetPostHandler : IRequestHandler<GetPostRequest, GetPostResponse>
    {
        private readonly HrcExamDbContext _db;

        public GetPostHandler(HrcExamDbContext db)
        {
            _db = db;
        }

        public async Task<GetPostResponse> Handle(GetPostRequest request, CancellationToken cancellationToken)
        {
            var post = await _db.Posts.FindAsync(request.Id);

            var response = new GetPostResponse
            {
                Id = post.Id,
                Title = post.Title,
                Body = post.Body,
                CreatedAt = post.CreatedAt,
                Comments = post.Comments.Select(c => new Comment
                { 
                    Id = c.Id,
                    Author = c.Author,
                    Body = c.Body,
                    CreatedAt = c.CreatedAt
                })
            };

            return response;
        }
    }
}
