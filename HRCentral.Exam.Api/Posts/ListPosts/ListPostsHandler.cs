using HRCentral.Exam.Api.Comments;
using HRCentral.Exam.Api.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HRCentral.Exam.Api.Posts.ListPosts
{
    public class ListPostsHandler : IRequestHandler<ListPostsRequest, ListPostsResponse>
    {
        private const int _pageSize = 10;
        private readonly HrcExamDbContext _db;

        public ListPostsHandler(HrcExamDbContext db)
        {
            _db = db;
        }

        public async Task<ListPostsResponse> Handle(ListPostsRequest request, CancellationToken cancellationToken)
        {
            var posts = await _db.Posts.Select(p => new Post
            {
                Body = p.Body,
                Title = p.Title,
                Id = p.Id,
                CreatedAt = p.CreatedAt,
                CommentCount = CountComments(p.Comments)
            }).OrderByDescending(p => p.CreatedAt).ToListAsync();

            var response = new ListPostsResponse
            {
                Posts = posts.Skip(_pageSize * request.Page).Take(_pageSize)
            };

            return response;
        }

        private static int CountComments(ICollection<Comment> comments)
        {
            return comments.Count;
        }
    }
}
