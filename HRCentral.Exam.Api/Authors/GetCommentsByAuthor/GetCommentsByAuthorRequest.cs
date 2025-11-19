using MediatR;

namespace HRCentral.Exam.Api.Authors.GetPostsByAuthor
{
    public class GetCommentsByAuthorRequest : IRequest<GetCommentsByAuthorResponse>
    {
        public string Name { get; set; }
    }
}
