using HRCentral.Exam.Api.Comments;
using HRCentral.Exam.Api.Posts;
using Microsoft.EntityFrameworkCore;

namespace HRCentral.Exam.Api.Data
{
    public class HrcExamDbContext : DbContext
    {
        public virtual DbSet<Post> Posts { get; set; }
        public virtual DbSet<Comment> Comments { get; set; }

        public HrcExamDbContext(DbContextOptions<HrcExamDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(HrcExamDbContext).Assembly);
            modelBuilder.Entity<Post>().HasMany(p => p.Comments).WithOne(c => c.Post).HasForeignKey(c => c.PostId);

            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                entityType.SetTableName(entityType.ClrType.Name);
            }
        }
    }
}
