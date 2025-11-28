namespace HRCentral.Exam.Api.Comments
{
    public class CommentAttachment
    {
        public int Id { get; set; }
        public int CommentId { get; set; }
        public string FileName { get; set; } = null!;
        public string ContentType { get; set; } = null!;
        public string StoragePath { get; set; } = null!;

        public virtual Comment Comment { get; set; } = null!;
    }
}
