using HRCentral.Exam.Api.Posts.GetPost;
using HRCentral.Exam.Api.Posts.ListPosts;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace HRCentral.Exam.Api.Posts
{
    [Route("Post")]
    public class PostController : Controller
    {
        private readonly IMediator _mediator;

        public PostController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [Route("")]
        public async Task<IActionResult> Index(int? page = 0)
        {
            var request = new ListPostsRequest { Page = page.GetValueOrDefault() };
            var response = await _mediator.Send(request);
            return Ok(response.Posts);
        }

        [Route("{id}")]
        public async Task<IActionResult> GetPost(int id)
        {
            var request = new GetPostRequest { Id = id };
            var response = await _mediator.Send(request);
            return Ok(response);
        }
    }
}
