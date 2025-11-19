namespace HRCentral.Exam.Api.Authors.GetPostsByAuthor
{
    public class GetCommentsByAuthorResponse
    {
        public IEnumerable<Comment> Comments { get; set; }
    }

    public class Comment
    {
        public int Id { get; set; }
        public string Body { get; set; }
        public string Author { get; set; }
        public DateTime CreatedAt { get; set; }
        public int PostId { get; set; }
    }
}
