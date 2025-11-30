using HRCentral.Exam.Api.Comments.CreateComment;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace HRCentral.Exam.Api.Comments
{
    [Route("Post/{postId}/comment")]
    public class CommentController : Controller
    {
        private readonly IMediator _mediator;

        public CommentController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> Post(int postId, [FromForm] CreateCommentRequest comment)
        {
            comment.PostId = postId;

            await _mediator.Send(comment);

            return NoContent();
        }
    }
}
