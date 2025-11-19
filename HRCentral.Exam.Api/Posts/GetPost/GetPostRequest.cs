using MediatR;

namespace HRCentral.Exam.Api.Posts.GetPost
{
    public class GetPostRequest : IRequest<GetPostResponse>
    {
        public int Id { get; set; }
    }
}
