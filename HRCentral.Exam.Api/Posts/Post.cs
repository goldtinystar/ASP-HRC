using HRCentral.Exam.Api.Comments;

namespace HRCentral.Exam.Api.Posts
{
    public class Post
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Body { get; set; }
        public DateTime CreatedAt { get; set; }

        public int CommentCount => Comments.Count();
        public virtual ICollection<Comment> Comments { get; set; }
    }
}
