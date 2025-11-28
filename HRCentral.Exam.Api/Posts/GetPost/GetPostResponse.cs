using HRCentral.Exam.Api.Comments;

namespace HRCentral.Exam.Api.Posts.GetPost
{
    public class GetPostResponse
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Body { get; set; }
        public DateTime CreatedAt { get; set; }

        public IEnumerable<Comment> Comments { get; set; }
    }

    public class Comment
    {
        public int Id { get; set; }
        public string Body { get; set; }
        public string Author { get; set; }
        public DateTime CreatedAt { get; set; }
        public IEnumerable<CommentAttachment> Attachments { get; set; } = new List<CommentAttachment>();
    }
    public class CommentAttachment
    {
        public int Id { get; set; }
        public string FileName { get; set; }
        public string ContentType { get; set; }
        public string StoragePath { get; set; }
    }
}
