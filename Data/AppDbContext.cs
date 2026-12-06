using CookingCourseAPI.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace CookingCourseAPI.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }
        public DbSet<Recipe> Recipes { get; set; }
        public DbSet<Rating> Ratings { get; set; }
        public DbSet<Blog> Blogs { get; set; }
        public DbSet<Comment> Comments { get; set; }
        public DbSet<BlogReport> BlogReports { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<LearningPath> LearningPaths { get; set; }
        public DbSet<LearningPathCourse> learningPathCourses { get; set; }
        public DbSet<News> News { get; set; }
        public DbSet<FavoriteRecipe> FavoriteRecipes { get; set; }
        public DbSet<CommentReport> CommentReports { get; set; }
        public DbSet<CourseVideo> CourseVideos { get; set; }
        public DbSet<CompletedCourseVideo> CompletedCourseVideos { get; set; }
        public DbSet<CourseProgress> CourseProgresses { get; set; }
        public DbSet<LearningPathProgress> LearningPathProgresses { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }
        public DbSet<CommentLike> CommentLikes { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // User - Enrollment (n-n)
            modelBuilder.Entity<Enrollment>()
                .HasKey(e => new { e.UserId, e.CourseId });

            modelBuilder.Entity<Enrollment>()
                .HasOne(e => e.User)
                .WithMany(u => u.Enrollments)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Restrict); // Tránh xóa User nếu có Enrollment

            // Tránh xóa Course nếu có Enrollment

            // Blog - Comment (1-n)
            modelBuilder.Entity<Comment>()
                .HasOne(c => c.User)
                .WithMany(u => u.Comments)
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Comment>()
                .HasOne(c => c.Blog)
                .WithMany(b => b.Comments)
                .HasForeignKey(c => c.BlogId)
                .OnDelete(DeleteBehavior.Cascade);

            // Comment - ParentComment (self-reference 1-n)


            // Blog - BlogReport (1-n)
            modelBuilder.Entity<BlogReport>()
                .HasOne(br => br.Blog)
                .WithMany(b => b.Reports)
                .HasForeignKey(br => br.BlogId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<CommentReport>()
                .HasOne(cr => cr.User)
                .WithMany()
                .HasForeignKey(cr => cr.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Rating - Course/User (n-1)
            //modelBuilder.Entity<Rating>()
            //    .HasOne(r => r.Course)
            //    .WithMany(c => c.Ratings)
            //    .HasForeignKey(r => r.CourseId)
            //    .OnDelete(DeleteBehavior.Restrict);
            // Khai báo khóa chính cho bảng trung gian
            modelBuilder.Entity<LearningPathCourse>()
                .HasKey(lpc => new { lpc.LearningPathId, lpc.CourseId });

            modelBuilder.Entity<LearningPathCourse>()
                .HasOne(lpc => lpc.LearningPath)
                .WithMany(lp => lp.LearningPathCourses)
                .HasForeignKey(lpc => lpc.LearningPathId);

            modelBuilder.Entity<LearningPathCourse>()
                .HasOne(lpc => lpc.Course)
                .WithMany()
                .HasForeignKey(lpc => lpc.CourseId);
            modelBuilder.Entity<Rating>()
                .HasOne(r => r.User)
                .WithMany(u => u.Ratings)
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // FavoriteRecipe (n-n)
            modelBuilder.Entity<FavoriteRecipe>()
                .HasKey(fr => new { fr.UserId, fr.RecipeId });

            modelBuilder.Entity<FavoriteRecipe>()
                .HasOne(fr => fr.User)
                .WithMany(u => u.FavoriteRecipes)
                .HasForeignKey(fr => fr.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<FavoriteRecipe>()
                .HasOne(fr => fr.Recipe)
                .WithMany(r => r.FavoriteRecipes)
                .HasForeignKey(fr => fr.RecipeId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Recipe>()
                 .HasOne(r => r.CourseVideo)
                 .WithOne(v => v.Recipe) // dùng đúng thuộc tính navigation trong CourseVideo
                 .HasForeignKey<Recipe>(r => r.CourseVideoId)
                 .OnDelete(DeleteBehavior.Cascade);

            // CourseProgress relationships
            modelBuilder.Entity<CourseProgress>()
                .HasOne(cp => cp.User)
                .WithMany(u => u.CourseProgresses)
                .HasForeignKey(cp => cp.UserId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<CourseProgress>()
                .HasOne(cp => cp.Course)
                .WithMany(c => c.CourseProgresses)
                .HasForeignKey(cp => cp.CourseId)
                .OnDelete(DeleteBehavior.NoAction);

            // Đánh index
            modelBuilder.Entity<CourseProgress>()
                .HasIndex(cp => new { cp.UserId, cp.CourseId })
                .IsUnique();

            // CompletedCourseVideo relationships
            modelBuilder.Entity<CompletedCourseVideo>()
                .HasOne(ccv => ccv.CourseVideo)
                .WithMany(cv => cv.CompletedCourseVideos)
                .HasForeignKey(ccv => ccv.CourseVideoId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<CompletedCourseVideo>()
                .HasOne(ccv => ccv.CourseProgress)
                .WithMany(cp => cp.CompletedCourseVideos)
                .HasForeignKey(ccv => ccv.CourseProgressId)
                .OnDelete(DeleteBehavior.NoAction);

            // Đánh index
            modelBuilder.Entity<CompletedCourseVideo>()
                .HasIndex(ccv => new
                {
                    ccv.CourseProgressId,
                    ccv.CourseVideoId
                })
                .IsUnique();

            modelBuilder.Entity<CommentLike>(entity =>
            {
                entity.HasKey(x => new { x.CommentId, x.UserId });

                entity.HasOne(x => x.Comment)
                    .WithMany(x => x.Likes)
                    .HasForeignKey(x => x.CommentId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(x => x.User)
                    .WithMany()
                    .HasForeignKey(x => x.UserId)
                    .OnDelete(DeleteBehavior.NoAction);
            });
        }
    }
}
