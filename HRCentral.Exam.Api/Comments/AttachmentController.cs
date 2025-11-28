using HRCentral.Exam.Api.Data;
using HRCentral.Exam.Api.Storage;
using Microsoft.AspNetCore.Mvc;

namespace HRCentral.Exam.Api.Comments
{
    [Route("attachment")]
    public class AttachmentController : Controller
    {
        private readonly HrcExamDbContext _db;
        private readonly IFileStorage _fileStorage;

        public AttachmentController(HrcExamDbContext db, IFileStorage fileStorage)
        {
            _db = db;
            _fileStorage = fileStorage;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id, CancellationToken cancellationToken)
        {
            var attachment = await _db.CommentAttachments.FindAsync(new object[] { id }, cancellationToken);
            
            if (attachment == null)
            {
                return NotFound();
            }

            var stream = await _fileStorage.OpenReadAsync(attachment.StoragePath, cancellationToken);
            
            return File(stream, attachment.ContentType, attachment.FileName);
        }
    }
}

