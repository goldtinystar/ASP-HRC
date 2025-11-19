using MediatR;

namespace HRCentral.Exam.Api.Posts.ListPosts
{
    public class ListPostsRequest : IRequest<ListPostsResponse>
    {
        public int Page { get; set; }
    }
}
