using HRCentral.Exam.Api.Authors.GetPostsByAuthor;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace HRCentral.Exam.Api.Authors
{
    [Route("Author")]
    public class AuthorController : Controller
    {
        private readonly IMediator _mediator;

        public AuthorController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [Route("{name}")]
        public async Task<IActionResult> GetCommentsByAuthor(string name)
        {
            var request = new GetCommentsByAuthorRequest
            {
                Name = name
            };

            var response = await _mediator.Send(request);

            return Ok(response.Comments);
        }
    }
}
