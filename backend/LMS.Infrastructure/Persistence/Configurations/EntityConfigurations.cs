using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LMS.Domain.Entities;
using LMS.Domain.Enums;

namespace LMS.Infrastructure.Persistence.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("users");
        builder.HasKey(u => u.Id);
        builder.Property(u => u.Id).HasColumnName("id");
        builder.Property(u => u.FullName).HasColumnName("full_name").HasMaxLength(256).IsRequired();
        builder.Property(u => u.Email).HasColumnName("email").HasMaxLength(256).IsRequired();
        builder.Property(u => u.PasswordHash).HasColumnName("password_hash").HasMaxLength(512).IsRequired();
        builder.Property(u => u.AvatarUrl).HasColumnName("avatar_url").HasMaxLength(512).IsRequired();
        builder.Property(u => u.Role).HasColumnName("role").HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(u => u.IsActive).HasColumnName("is_active").IsRequired();
        builder.Property(u => u.IsEmailVerified).HasColumnName("is_email_verified").IsRequired().HasDefaultValue(false);
        builder.Property(u => u.OtpCode).HasColumnName("otp_code").HasMaxLength(10);
        builder.Property(u => u.OtpExpiresAt).HasColumnName("otp_expires_at");
        builder.Property(u => u.PasswordResetToken).HasColumnName("password_reset_token").HasMaxLength(256);
        builder.Property(u => u.PasswordResetExpiresAt).HasColumnName("password_reset_expires_at");
        builder.Property(u => u.CreatedAt).HasColumnName("created_at").IsRequired();
        builder.Property(u => u.UpdatedAt).HasColumnName("updated_at");
        builder.Property(u => u.IsDeleted).HasColumnName("is_deleted").IsRequired();

        builder.HasIndex(u => u.Email).IsUnique();
        builder.HasQueryFilter(u => !u.IsDeleted);

        builder.HasMany(u => u.TeachingCourses).WithOne(c => c.Instructor).HasForeignKey(c => c.InstructorId).OnDelete(DeleteBehavior.Restrict);
        builder.HasMany(u => u.Enrollments).WithOne(e => e.User).HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasMany(u => u.Orders).WithOne(o => o.User).HasForeignKey(o => o.UserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasMany(u => u.RefreshTokens).WithOne(rt => rt.User).HasForeignKey(rt => rt.UserId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(u => u.OAuthAccounts).WithOne(oa => oa.User).HasForeignKey(oa => oa.UserId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(u => u.ClassMemberships).WithOne(cm => cm.User).HasForeignKey(cm => cm.UserId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(u => u.Profile).WithOne(p => p.User).HasForeignKey<UserProfile>(p => p.UserId).OnDelete(DeleteBehavior.Cascade);
    }
}

public class UserProfileConfiguration : IEntityTypeConfiguration<UserProfile>
{
    public void Configure(EntityTypeBuilder<UserProfile> builder)
    {
        builder.ToTable("user_profiles");
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).HasColumnName("id");
        builder.Property(p => p.UserId).HasColumnName("user_id").IsRequired();
        builder.Property(p => p.Bio).HasColumnName("bio").HasMaxLength(1000);
        builder.Property(p => p.PhoneNumber).HasColumnName("phone_number").HasMaxLength(50);
        builder.Property(p => p.DateOfBirth).HasColumnName("date_of_birth");
        builder.Property(p => p.CreatedAt).HasColumnName("created_at").IsRequired();
        builder.Property(p => p.UpdatedAt).HasColumnName("updated_at");
        builder.Property(p => p.IsDeleted).HasColumnName("is_deleted").IsRequired();

        builder.HasIndex(p => p.UserId).IsUnique();
        builder.HasQueryFilter(p => !p.IsDeleted);
    }
}

public class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.ToTable("categories");
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).HasColumnName("id");
        builder.Property(c => c.Name).HasColumnName("name").HasMaxLength(256).IsRequired();
        builder.Property(c => c.Slug).HasColumnName("slug").HasMaxLength(256).IsRequired();
        builder.Property(c => c.ParentCategoryId).HasColumnName("parent_category_id");
        builder.Property(c => c.CreatedAt).HasColumnName("created_at").IsRequired();
        builder.Property(c => c.UpdatedAt).HasColumnName("updated_at");
        builder.Property(c => c.IsDeleted).HasColumnName("is_deleted").IsRequired();

        builder.HasIndex(c => c.Slug).IsUnique();
        builder.HasQueryFilter(c => !c.IsDeleted);

        builder.HasMany(c => c.Children).WithOne(c => c.ParentCategory).HasForeignKey(c => c.ParentCategoryId).OnDelete(DeleteBehavior.Restrict);
        builder.HasMany(c => c.Courses).WithOne(c => c.Category).HasForeignKey(c => c.CategoryId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class CourseConfiguration : IEntityTypeConfiguration<Course>
{
    public void Configure(EntityTypeBuilder<Course> builder)
    {
        builder.ToTable("courses");
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).HasColumnName("id");
        builder.Property(c => c.Title).HasColumnName("title").HasMaxLength(512).IsRequired();
        builder.Property(c => c.Slug).HasColumnName("slug").HasMaxLength(256).IsRequired();
        builder.Property(c => c.Description).HasColumnName("description").HasMaxLength(2000).IsRequired();
        builder.Property(c => c.ThumbnailUrl).HasColumnName("thumbnail_url").HasMaxLength(512).IsRequired();
        builder.Property(c => c.Price).HasColumnName("price").HasPrecision(18, 2).IsRequired();
        builder.Property(c => c.InstructorId).HasColumnName("instructor_id").IsRequired();
        builder.Property(c => c.CategoryId).HasColumnName("category_id").IsRequired();
        builder.Property(c => c.Status).HasColumnName("status").HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(c => c.Level).HasColumnName("level").HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(c => c.CreatedAt).HasColumnName("created_at").IsRequired();
        builder.Property(c => c.UpdatedAt).HasColumnName("updated_at");
        builder.Property(c => c.IsDeleted).HasColumnName("is_deleted").IsRequired();

        builder.HasIndex(c => c.Slug).IsUnique();
        builder.HasQueryFilter(c => !c.IsDeleted);

        builder.HasOne(c => c.Instructor).WithMany(u => u.TeachingCourses).HasForeignKey(c => c.InstructorId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(c => c.Category).WithMany(c => c.Courses).HasForeignKey(c => c.CategoryId).OnDelete(DeleteBehavior.Restrict);
        builder.HasMany(c => c.Sections).WithOne(s => s.Course).HasForeignKey(s => s.CourseId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(c => c.Enrollments).WithOne(e => e.Course).HasForeignKey(e => e.CourseId).OnDelete(DeleteBehavior.Restrict);
        builder.HasMany(c => c.Orders).WithOne(o => o.Course).HasForeignKey(o => o.CourseId).OnDelete(DeleteBehavior.Restrict);
        builder.HasMany(c => c.LiveSessions).WithOne(ls => ls.Course).HasForeignKey(ls => ls.CourseId).OnDelete(DeleteBehavior.Cascade);
    }
}

public class SectionConfiguration : IEntityTypeConfiguration<Section>
{
    public void Configure(EntityTypeBuilder<Section> builder)
    {
        builder.ToTable("sections");
        builder.HasKey(s => s.Id);
        builder.Property(s => s.Id).HasColumnName("id");
        builder.Property(s => s.Title).HasColumnName("title").HasMaxLength(512).IsRequired();
        builder.Property(s => s.OrderIndex).HasColumnName("order_index").IsRequired();
        builder.Property(s => s.CourseId).HasColumnName("course_id").IsRequired();
        builder.Property(s => s.CreatedAt).HasColumnName("created_at").IsRequired();
        builder.Property(s => s.UpdatedAt).HasColumnName("updated_at");
        builder.Property(s => s.IsDeleted).HasColumnName("is_deleted").IsRequired();

        builder.HasQueryFilter(s => !s.IsDeleted);
        builder.HasIndex(s => new { s.CourseId, s.OrderIndex }).IsUnique();

        builder.HasOne(s => s.Course).WithMany(c => c.Sections).HasForeignKey(s => s.CourseId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(s => s.Lessons).WithOne(l => l.Section).HasForeignKey(l => l.SectionId).OnDelete(DeleteBehavior.Cascade);
    }
}

public class LessonConfiguration : IEntityTypeConfiguration<Lesson>
{
    public void Configure(EntityTypeBuilder<Lesson> builder)
    {
        builder.ToTable("lessons");
        builder.HasKey(l => l.Id);
        builder.Property(l => l.Id).HasColumnName("id");
        builder.Property(l => l.Title).HasColumnName("title").HasMaxLength(512).IsRequired();
        builder.Property(l => l.Description).HasColumnName("description").HasMaxLength(2000);
        builder.Property(l => l.Type).HasColumnName("type").HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(l => l.VideoUrl).HasColumnName("video_url").HasMaxLength(512);
        builder.Property(l => l.ContentUrl).HasColumnName("content_url").HasMaxLength(1024);
        builder.Property(l => l.ContentType)
               .HasColumnName("content_type")
               .HasConversion<string>()
               .HasMaxLength(32)
               .IsRequired();
        builder.Property(l => l.ContentSizeBytes).HasColumnName("content_size_bytes").IsRequired();
        builder.Property(l => l.DurationSeconds).HasColumnName("duration_seconds").IsRequired();
        builder.Property(l => l.OrderIndex).HasColumnName("order_index").IsRequired();
        builder.Property(l => l.IsFree).HasColumnName("is_free").IsRequired();
        builder.Property(l => l.SectionId).HasColumnName("section_id").IsRequired();
        builder.Property(l => l.CreatedAt).HasColumnName("created_at").IsRequired();
        builder.Property(l => l.UpdatedAt).HasColumnName("updated_at");
        builder.Property(l => l.IsDeleted).HasColumnName("is_deleted").IsRequired();

        builder.HasQueryFilter(l => !l.IsDeleted);
        builder.HasIndex(l => new { l.SectionId, l.OrderIndex }).IsUnique();

        builder.HasOne(l => l.Section).WithMany(s => s.Lessons).HasForeignKey(l => l.SectionId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(l => l.Attachments).WithOne(a => a.Lesson).HasForeignKey(a => a.LessonId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(l => l.Quiz).WithOne(q => q.Lesson).HasForeignKey<Quiz>(q => q.LessonId).OnDelete(DeleteBehavior.Cascade);
    }
}

public class AttachmentConfiguration : IEntityTypeConfiguration<Attachment>
{
    public void Configure(EntityTypeBuilder<Attachment> builder)
    {
        builder.ToTable("attachments");
        builder.HasKey(a => a.Id);
        builder.Property(a => a.Id).HasColumnName("id");
        builder.Property(a => a.LessonId).HasColumnName("lesson_id").IsRequired();
        builder.Property(a => a.FileName).HasColumnName("file_name").HasMaxLength(256).IsRequired();
        builder.Property(a => a.FileUrl).HasColumnName("file_url").HasMaxLength(512).IsRequired();
        builder.Property(a => a.FileSize).HasColumnName("file_size").IsRequired();
        builder.Property(a => a.CreatedAt).HasColumnName("created_at").IsRequired();
        builder.Property(a => a.UpdatedAt).HasColumnName("updated_at");
        builder.Property(a => a.IsDeleted).HasColumnName("is_deleted").IsRequired();

        builder.HasQueryFilter(a => !a.IsDeleted);
        builder.HasOne(a => a.Lesson).WithMany(l => l.Attachments).HasForeignKey(a => a.LessonId).OnDelete(DeleteBehavior.Cascade);
    }
}

public class EnrollmentConfiguration : IEntityTypeConfiguration<Enrollment>
{
    public void Configure(EntityTypeBuilder<Enrollment> builder)
    {
        builder.ToTable("enrollments");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).HasColumnName("id");
        builder.Property(e => e.UserId).HasColumnName("user_id").IsRequired();
        builder.Property(e => e.CourseId).HasColumnName("course_id").IsRequired();
        builder.Property(e => e.Status).HasColumnName("status").HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(e => e.EnrolledAt).HasColumnName("enrolled_at").IsRequired();
        builder.Property(e => e.CompletedAt).HasColumnName("completed_at");
        builder.Property(e => e.ExpiresAt).HasColumnName("expires_at");
        builder.Property(e => e.CreatedAt).HasColumnName("created_at").IsRequired();
        builder.Property(e => e.UpdatedAt).HasColumnName("updated_at");
        builder.Property(e => e.IsDeleted).HasColumnName("is_deleted").IsRequired();

        builder.HasIndex(e => new { e.UserId, e.CourseId }).IsUnique();
        builder.HasQueryFilter(e => !e.IsDeleted);

        builder.HasOne(e => e.User).WithMany(u => u.Enrollments).HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(e => e.Course).WithMany(c => c.Enrollments).HasForeignKey(e => e.CourseId).OnDelete(DeleteBehavior.Restrict);
        builder.HasMany(e => e.LessonProgresses).WithOne(lp => lp.Enrollment).HasForeignKey(lp => lp.EnrollmentId).OnDelete(DeleteBehavior.Cascade);
    }
}

public class LessonProgressConfiguration : IEntityTypeConfiguration<LessonProgress>
{
    public void Configure(EntityTypeBuilder<LessonProgress> builder)
    {
        builder.ToTable("lesson_progresses");
        builder.HasKey(lp => lp.Id);
        builder.Property(lp => lp.Id).HasColumnName("id");
        builder.Property(lp => lp.EnrollmentId).HasColumnName("enrollment_id").IsRequired();
        builder.Property(lp => lp.LessonId).HasColumnName("lesson_id").IsRequired();
        builder.Property(lp => lp.IsCompleted).HasColumnName("is_completed").IsRequired();
        builder.Property(lp => lp.WatchedSeconds).HasColumnName("watched_seconds").IsRequired();
        builder.Property(lp => lp.CompletedAt).HasColumnName("completed_at");
        builder.Property(lp => lp.CreatedAt).HasColumnName("created_at").IsRequired();
        builder.Property(lp => lp.UpdatedAt).HasColumnName("updated_at");
        builder.Property(lp => lp.IsDeleted).HasColumnName("is_deleted").IsRequired();

        builder.HasIndex(lp => new { lp.EnrollmentId, lp.LessonId }).IsUnique();
        builder.HasQueryFilter(lp => !lp.IsDeleted);

        builder.HasOne(lp => lp.Enrollment).WithMany(e => e.LessonProgresses).HasForeignKey(lp => lp.EnrollmentId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(lp => lp.Lesson).WithMany().HasForeignKey(lp => lp.LessonId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class QuizConfiguration : IEntityTypeConfiguration<Quiz>
{
    public void Configure(EntityTypeBuilder<Quiz> builder)
    {
        builder.ToTable("quizzes");
        builder.HasKey(q => q.Id);
        builder.Property(q => q.Id).HasColumnName("id");
        builder.Property(q => q.LessonId).HasColumnName("lesson_id").IsRequired();
        builder.Property(q => q.PassScore).HasColumnName("pass_score").IsRequired();
        builder.Property(q => q.TimeLimitSeconds).HasColumnName("time_limit_seconds").IsRequired();
        builder.Property(q => q.CreatedAt).HasColumnName("created_at").IsRequired();
        builder.Property(q => q.UpdatedAt).HasColumnName("updated_at");
        builder.Property(q => q.IsDeleted).HasColumnName("is_deleted").IsRequired();

        builder.HasIndex(q => q.LessonId).IsUnique();
        builder.HasQueryFilter(q => !q.IsDeleted);

        builder.HasOne(q => q.Lesson).WithOne(l => l.Quiz).HasForeignKey<Quiz>(q => q.LessonId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(q => q.Questions).WithOne(qs => qs.Quiz).HasForeignKey(qs => qs.QuizId).OnDelete(DeleteBehavior.Cascade);
    }
}

public class QuestionConfiguration : IEntityTypeConfiguration<Question>
{
    public void Configure(EntityTypeBuilder<Question> builder)
    {
        builder.ToTable("questions");
        builder.HasKey(q => q.Id);
        builder.Property(q => q.Id).HasColumnName("id");
        builder.Property(q => q.QuizId).HasColumnName("quiz_id").IsRequired();
        builder.Property(q => q.Content).HasColumnName("content").HasMaxLength(2000).IsRequired();
        builder.Property(q => q.Type).HasColumnName("type").HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(q => q.OrderIndex).HasColumnName("order_index").IsRequired();
        builder.Property(q => q.CreatedAt).HasColumnName("created_at").IsRequired();
        builder.Property(q => q.UpdatedAt).HasColumnName("updated_at");
        builder.Property(q => q.IsDeleted).HasColumnName("is_deleted").IsRequired();

        builder.HasIndex(q => new { q.QuizId, q.OrderIndex }).IsUnique();
        builder.HasQueryFilter(q => !q.IsDeleted);

        builder.HasOne(q => q.Quiz).WithMany(qz => qz.Questions).HasForeignKey(q => q.QuizId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(q => q.Answers).WithOne(a => a.Question).HasForeignKey(a => a.QuestionId).OnDelete(DeleteBehavior.Cascade);
    }
}

public class AnswerConfiguration : IEntityTypeConfiguration<Answer>
{
    public void Configure(EntityTypeBuilder<Answer> builder)
    {
        builder.ToTable("answers");
        builder.HasKey(a => a.Id);
        builder.Property(a => a.Id).HasColumnName("id");
        builder.Property(a => a.QuestionId).HasColumnName("question_id").IsRequired();
        builder.Property(a => a.Content).HasColumnName("content").HasMaxLength(2000).IsRequired();
        builder.Property(a => a.IsCorrect).HasColumnName("is_correct").IsRequired();
        builder.Property(a => a.CreatedAt).HasColumnName("created_at").IsRequired();
        builder.Property(a => a.UpdatedAt).HasColumnName("updated_at");
        builder.Property(a => a.IsDeleted).HasColumnName("is_deleted").IsRequired();

        builder.HasQueryFilter(a => !a.IsDeleted);
        builder.HasOne(a => a.Question).WithMany(q => q.Answers).HasForeignKey(a => a.QuestionId).OnDelete(DeleteBehavior.Cascade);
    }
}

public class QuizAttemptConfiguration : IEntityTypeConfiguration<QuizAttempt>
{
    public void Configure(EntityTypeBuilder<QuizAttempt> builder)
    {
        builder.ToTable("quiz_attempts");
        builder.HasKey(qa => qa.Id);
        builder.Property(qa => qa.Id).HasColumnName("id");
        builder.Property(qa => qa.UserId).HasColumnName("user_id").IsRequired();
        builder.Property(qa => qa.QuizId).HasColumnName("quiz_id").IsRequired();
        builder.Property(qa => qa.Score).HasColumnName("score").HasPrecision(5, 2).IsRequired();
        builder.Property(qa => qa.PassedAt).HasColumnName("passed_at");
        builder.Property(qa => qa.Answers).HasColumnName("answers").HasColumnType("nvarchar(max)").IsRequired();
        builder.Property(qa => qa.CreatedAt).HasColumnName("created_at").IsRequired();
        builder.Property(qa => qa.UpdatedAt).HasColumnName("updated_at");
        builder.Property(qa => qa.IsDeleted).HasColumnName("is_deleted").IsRequired();

        builder.HasIndex(qa => new { qa.UserId, qa.QuizId });
        builder.HasQueryFilter(qa => !qa.IsDeleted);

        builder.HasOne(qa => qa.User).WithMany().HasForeignKey(qa => qa.UserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(qa => qa.Quiz).WithMany().HasForeignKey(qa => qa.QuizId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ToTable("orders");
        builder.HasKey(o => o.Id);
        builder.Property(o => o.Id).HasColumnName("id");
        builder.Property(o => o.UserId).HasColumnName("user_id").IsRequired();
        builder.Property(o => o.CourseId).HasColumnName("course_id").IsRequired();
        builder.Property(o => o.Amount).HasColumnName("amount").HasPrecision(18, 2).IsRequired();
        builder.Property(o => o.Status).HasColumnName("status").HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(o => o.PaymentMethod).HasColumnName("payment_method").HasMaxLength(100).IsRequired();
        builder.Property(o => o.TransactionId).HasColumnName("transaction_id").HasMaxLength(256).IsRequired();
        builder.Property(o => o.PaidAt).HasColumnName("paid_at");
        builder.Property(o => o.CreatedAt).HasColumnName("created_at").IsRequired();
        builder.Property(o => o.UpdatedAt).HasColumnName("updated_at");
        builder.Property(o => o.IsDeleted).HasColumnName("is_deleted").IsRequired();

        builder.HasIndex(o => o.TransactionId).IsUnique();
        builder.HasQueryFilter(o => !o.IsDeleted);

        builder.HasOne(o => o.User).WithMany(u => u.Orders).HasForeignKey(o => o.UserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(o => o.Course).WithMany(c => c.Orders).HasForeignKey(o => o.CourseId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class LiveSessionConfiguration : IEntityTypeConfiguration<LiveSession>
{
    public void Configure(EntityTypeBuilder<LiveSession> builder)
    {
        builder.ToTable("live_sessions");
        builder.HasKey(ls => ls.Id);
        builder.Property(ls => ls.Id).HasColumnName("id");
        builder.Property(ls => ls.CourseId).HasColumnName("course_id").IsRequired();
        builder.Property(ls => ls.Title).HasColumnName("title").HasMaxLength(512).IsRequired();
        builder.Property(ls => ls.ScheduledAt).HasColumnName("scheduled_at").IsRequired();
        builder.Property(ls => ls.DurationMinutes).HasColumnName("duration_minutes").IsRequired();
        builder.Property(ls => ls.JitsiRoomId).HasColumnName("jitsi_room_id").HasMaxLength(256).IsRequired();
        builder.Property(ls => ls.Status).HasColumnName("status").HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(ls => ls.CreatedAt).HasColumnName("created_at").IsRequired();
        builder.Property(ls => ls.UpdatedAt).HasColumnName("updated_at");
        builder.Property(ls => ls.IsDeleted).HasColumnName("is_deleted").IsRequired();

        builder.HasQueryFilter(ls => !ls.IsDeleted);
        builder.HasOne(ls => ls.Course).WithMany(c => c.LiveSessions).HasForeignKey(ls => ls.CourseId).OnDelete(DeleteBehavior.Cascade);
    }
}

public class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
{
    public void Configure(EntityTypeBuilder<RefreshToken> builder)
    {
        builder.ToTable("refresh_tokens");
        builder.HasKey(rt => rt.Id);
        builder.Property(rt => rt.Id).HasColumnName("id");
        builder.Property(rt => rt.UserId).HasColumnName("user_id").IsRequired();
        builder.Property(rt => rt.Token).HasColumnName("token").HasMaxLength(512).IsRequired();
        builder.Property(rt => rt.ExpiresAt).HasColumnName("expires_at").IsRequired();
        builder.Property(rt => rt.IsRevoked).HasColumnName("is_revoked").IsRequired();
        builder.Property(rt => rt.CreatedAt).HasColumnName("created_at").IsRequired();
        builder.Property(rt => rt.UpdatedAt).HasColumnName("updated_at");
        builder.Property(rt => rt.IsDeleted).HasColumnName("is_deleted").IsRequired();

        builder.HasIndex(rt => rt.Token).IsUnique();
        builder.HasQueryFilter(rt => !rt.IsDeleted);
        builder.HasOne(rt => rt.User).WithMany(u => u.RefreshTokens).HasForeignKey(rt => rt.UserId).OnDelete(DeleteBehavior.Cascade);
    }
}

public class OAuthAccountConfiguration : IEntityTypeConfiguration<OAuthAccount>
{
    public void Configure(EntityTypeBuilder<OAuthAccount> builder)
    {
        builder.ToTable("oauth_accounts");
        builder.HasKey(oa => oa.Id);
        builder.Property(oa => oa.Id).HasColumnName("id");
        builder.Property(oa => oa.UserId).HasColumnName("user_id").IsRequired();
        builder.Property(oa => oa.Provider).HasColumnName("provider").HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(oa => oa.ProviderUserId).HasColumnName("provider_user_id").HasMaxLength(256).IsRequired();
        builder.Property(oa => oa.ProviderEmail).HasColumnName("provider_email").HasMaxLength(256);
        builder.Property(oa => oa.CreatedAt).HasColumnName("created_at").IsRequired();
        builder.Property(oa => oa.UpdatedAt).HasColumnName("updated_at");
        builder.Property(oa => oa.IsDeleted).HasColumnName("is_deleted").IsRequired();

        builder.HasIndex(oa => new { oa.Provider, oa.ProviderUserId }).IsUnique();
        builder.HasQueryFilter(oa => !oa.IsDeleted);
        builder.HasOne(oa => oa.User).WithMany(u => u.OAuthAccounts).HasForeignKey(oa => oa.UserId).OnDelete(DeleteBehavior.Cascade);
    }
}

public class OrganizationConfiguration : IEntityTypeConfiguration<Organization>
{
    public void Configure(EntityTypeBuilder<Organization> builder)
    {
        builder.ToTable("organizations");
        builder.HasKey(o => o.Id);
        builder.Property(o => o.Id).HasColumnName("id");
        builder.Property(o => o.Name).HasColumnName("name").HasMaxLength(256).IsRequired();
        builder.Property(o => o.Description).HasColumnName("description").HasMaxLength(1000);
        builder.Property(o => o.LogoUrl).HasColumnName("logo_url").HasMaxLength(512);
        builder.Property(o => o.IsActive).HasColumnName("is_active").IsRequired();
        builder.Property(o => o.CreatedAt).HasColumnName("created_at").IsRequired();
        builder.Property(o => o.UpdatedAt).HasColumnName("updated_at");
        builder.Property(o => o.IsDeleted).HasColumnName("is_deleted").IsRequired();

        builder.HasQueryFilter(o => !o.IsDeleted);
        builder.HasMany(o => o.Departments).WithOne(d => d.Organization).HasForeignKey(d => d.OrganizationId).OnDelete(DeleteBehavior.Cascade);
    }
}

public class DepartmentConfiguration : IEntityTypeConfiguration<Department>
{
    public void Configure(EntityTypeBuilder<Department> builder)
    {
        builder.ToTable("departments");
        builder.HasKey(d => d.Id);
        builder.Property(d => d.Id).HasColumnName("id");
        builder.Property(d => d.OrganizationId).HasColumnName("organization_id").IsRequired();
        builder.Property(d => d.Name).HasColumnName("name").HasMaxLength(256).IsRequired();
        builder.Property(d => d.Description).HasColumnName("description").HasMaxLength(1000);
        builder.Property(d => d.CreatedAt).HasColumnName("created_at").IsRequired();
        builder.Property(d => d.UpdatedAt).HasColumnName("updated_at");
        builder.Property(d => d.IsDeleted).HasColumnName("is_deleted").IsRequired();

        builder.HasQueryFilter(d => !d.IsDeleted);
        builder.HasOne(d => d.Organization).WithMany(o => o.Departments).HasForeignKey(d => d.OrganizationId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(d => d.Classrooms).WithOne(c => c.Department).HasForeignKey(c => c.DepartmentId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class ClassroomConfiguration : IEntityTypeConfiguration<Classroom>
{
    public void Configure(EntityTypeBuilder<Classroom> builder)
    {
        builder.ToTable("classrooms");
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).HasColumnName("id");
        builder.Property(c => c.DepartmentId).HasColumnName("department_id");
        builder.Property(c => c.Name).HasColumnName("name").HasMaxLength(256).IsRequired();
        builder.Property(c => c.Description).HasColumnName("description").HasMaxLength(1000);
        builder.Property(c => c.Code).HasColumnName("code").HasMaxLength(64);
        builder.Property(c => c.IsActive).HasColumnName("is_active").IsRequired();
        builder.Property(c => c.CreatedAt).HasColumnName("created_at").IsRequired();
        builder.Property(c => c.UpdatedAt).HasColumnName("updated_at");
        builder.Property(c => c.IsDeleted).HasColumnName("is_deleted").IsRequired();

        builder.HasQueryFilter(c => !c.IsDeleted);
        builder.HasOne(c => c.Department).WithMany(d => d.Classrooms).HasForeignKey(c => c.DepartmentId).OnDelete(DeleteBehavior.Restrict);
        builder.HasMany(c => c.Members).WithOne(m => m.Classroom).HasForeignKey(m => m.ClassroomId).OnDelete(DeleteBehavior.Cascade);
    }
}

public class ClassMemberConfiguration : IEntityTypeConfiguration<ClassMember>
{
    public void Configure(EntityTypeBuilder<ClassMember> builder)
    {
        builder.ToTable("class_members");
        builder.HasKey(m => m.Id);
        builder.Property(m => m.Id).HasColumnName("id");
        builder.Property(m => m.ClassroomId).HasColumnName("classroom_id").IsRequired();
        builder.Property(m => m.UserId).HasColumnName("user_id").IsRequired();
        builder.Property(m => m.Role).HasColumnName("role").HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(m => m.JoinedAt).HasColumnName("joined_at").IsRequired();
        builder.Property(m => m.CreatedAt).HasColumnName("created_at").IsRequired();
        builder.Property(m => m.UpdatedAt).HasColumnName("updated_at");
        builder.Property(m => m.IsDeleted).HasColumnName("is_deleted").IsRequired();

        builder.HasIndex(m => new { m.ClassroomId, m.UserId }).IsUnique();
        builder.HasQueryFilter(m => !m.IsDeleted);
        builder.HasOne(m => m.Classroom).WithMany(c => c.Members).HasForeignKey(m => m.ClassroomId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(m => m.User).WithMany(u => u.ClassMemberships).HasForeignKey(m => m.UserId).OnDelete(DeleteBehavior.Cascade);
    }
}
