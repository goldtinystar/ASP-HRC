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
            var posts = await _db.Posts
                .AsNoTracking()
                .Skip(_pageSize * request.Page)
                .Take(_pageSize)
                .Select(p => new Post
            {
                Body = p.Body,
                Title = p.Title,
                Id = p.Id,
                CreatedAt = p.CreatedAt,
                CommentCount = p.Comments.Count()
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
