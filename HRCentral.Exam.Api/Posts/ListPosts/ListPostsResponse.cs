using HRCentral.Exam.Api.Comments;

namespace HRCentral.Exam.Api.Posts.ListPosts
{
    public class ListPostsResponse
    {
        public IEnumerable<Post> Posts { get; set; }
    }

    public class Post
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Body { get; set; }
        public DateTime CreatedAt { get; set; }
        public int CommentCount { get; set; }
    }
}
