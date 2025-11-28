using HRCentral.Exam.Api.Posts;

namespace HRCentral.Exam.Api.Comments
{
    public class Comment
    {
        public int Id { get; set; }
        public string Body { get; set; }
        public string Author { get; set; }
        public DateTime CreatedAt { get; set; }
        public int PostId { get; set; }
        public virtual Post Post { get; set; }
        public virtual ICollection<CommentAttachment> Attachments { get; set; } = new List<CommentAttachment>();
    }
}
