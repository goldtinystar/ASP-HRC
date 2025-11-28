using MediatR;

namespace HRCentral.Exam.Api.Comments.CreateComment
{
    public class CreateCommentRequest : IRequest
    {
        public string Author { get; set; }
        public int PostId { get; set; }
        public string Body { get; set; }

        public IFormFile? Attachment { get; set; }
    }
}
