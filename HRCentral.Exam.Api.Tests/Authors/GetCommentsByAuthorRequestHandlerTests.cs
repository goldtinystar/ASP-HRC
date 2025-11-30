using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using HRCentral.Exam.Api.Authors.GetPostsByAuthor;
using HRCentral.Exam.Api.Comments;
using HRCentral.Exam.Api.Data;
using Microsoft.EntityFrameworkCore;
using Xunit;
using DbComment = HRCentral.Exam.Api.Comments.Comment;

namespace HRCentral.Exam.Api.Tests.Authors
{
    public class GetCommentsByAuthorRequestHandlerTests
    {
        private static HrcExamDbContext CreateContext()
        {
            var options = new DbContextOptionsBuilder<HrcExamDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new HrcExamDbContext(options);
        }

        [Fact]
        public async Task Returns_10_Recent_Comments_For_Author()
        {
            using var db = CreateContext();

            var author = "Alice";

            for (int i = 0; i < 12; i++)
            {
                db.Comments.Add(new DbComment
                {
                    Author = author,
                    Body = $"Comment {i}",
                    CreatedAt = DateTime.UtcNow.AddMinutes(-i),
                    PostId = 123
                });
            }

            db.Comments.Add(new DbComment
            {
                Author = "Bob",
                Body = "Other author's comment",
                CreatedAt = DateTime.UtcNow,
                PostId = 999
            });

            await db.SaveChangesAsync();

            var handler = new GetCommentsByAuthorRequestHandler(db);

            var response = await handler.Handle(
                new GetCommentsByAuthorRequest { Name = author },
                CancellationToken.None);

            var comments = response.Comments.ToList();

            Assert.Equal(10, comments.Count);
            Assert.All(comments, c => Assert.Equal(author, c.Author));
            Assert.All(comments, c => Assert.Equal(123, c.PostId));
            Assert.True(comments[0].CreatedAt >= comments[^1].CreatedAt);
        }
    }
}
