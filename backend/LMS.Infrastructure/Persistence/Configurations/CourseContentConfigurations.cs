using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LMS.Domain.Entities;
using LMS.Domain.Enums;

namespace LMS.Infrastructure.Persistence.Configurations;

// ─────────────────────────────────────────────────────────────────────────────
// LessonPrerequisite
// ─────────────────────────────────────────────────────────────────────────────
public class LessonPrerequisiteConfiguration : IEntityTypeConfiguration<LessonPrerequisite>
{
    public void Configure(EntityTypeBuilder<LessonPrerequisite> builder)
    {
        builder.ToTable("lesson_prerequisites");
        builder.HasKey(lp => lp.Id);
        builder.Property(lp => lp.Id).HasColumnName("id");
        builder.Property(lp => lp.LessonId).HasColumnName("lesson_id").IsRequired();
        builder.Property(lp => lp.PrerequisiteLessonId).HasColumnName("prerequisite_lesson_id").IsRequired();
        builder.Property(lp => lp.CreatedAt).HasColumnName("created_at").IsRequired();
        builder.Property(lp => lp.UpdatedAt).HasColumnName("updated_at");
        builder.Property(lp => lp.IsDeleted).HasColumnName("is_deleted").IsRequired();

        // A lesson cannot require itself — enforced at DB and business-logic layer
        builder.ToTable(t => t.HasCheckConstraint(
            "chk_no_self_prerequisite", "lesson_id <> prerequisite_lesson_id"));

        builder.HasIndex(lp => new { lp.LessonId, lp.PrerequisiteLessonId }).IsUnique();
        builder.HasIndex(lp => lp.PrerequisiteLessonId);
        builder.HasQueryFilter(lp => !lp.IsDeleted);

        // The locked lesson
        builder.HasOne(lp => lp.Lesson)
               .WithMany(l => l.Prerequisites)
               .HasForeignKey(lp => lp.LessonId)
               .OnDelete(DeleteBehavior.Cascade);

        // The lesson that must be completed first
        builder.HasOne(lp => lp.PrerequisiteLesson)
               .WithMany(l => l.DependentLessons)
               .HasForeignKey(lp => lp.PrerequisiteLessonId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}

// ─────────────────────────────────────────────────────────────────────────────
// SharedResource
// ─────────────────────────────────────────────────────────────────────────────
public class SharedResourceConfiguration : IEntityTypeConfiguration<SharedResource>
{
    public void Configure(EntityTypeBuilder<SharedResource> builder)
    {
        builder.ToTable("shared_resources");
        builder.HasKey(sr => sr.Id);
        builder.Property(sr => sr.Id).HasColumnName("id");
        builder.Property(sr => sr.Name).HasColumnName("name").HasMaxLength(512).IsRequired();
        builder.Property(sr => sr.Description).HasColumnName("description").HasMaxLength(2000);
        builder.Property(sr => sr.FileUrl).HasColumnName("file_url").HasMaxLength(1024).IsRequired();
        builder.Property(sr => sr.FileType)
               .HasColumnName("file_type")
               .HasConversion<string>()
               .HasMaxLength(32)
               .IsRequired();
        builder.Property(sr => sr.FileSizeBytes).HasColumnName("file_size_bytes").IsRequired();
        builder.Property(sr => sr.MimeType).HasColumnName("mime_type").HasMaxLength(128);
        builder.Property(sr => sr.Tags).HasColumnName("tags").HasMaxLength(1024);
        builder.Property(sr => sr.UploadedById).HasColumnName("uploaded_by_id").IsRequired();
        builder.Property(sr => sr.CreatedAt).HasColumnName("created_at").IsRequired();
        builder.Property(sr => sr.UpdatedAt).HasColumnName("updated_at");
        builder.Property(sr => sr.IsDeleted).HasColumnName("is_deleted").IsRequired();

        builder.HasIndex(sr => sr.FileType);
        builder.HasIndex(sr => sr.UploadedById);
        builder.HasQueryFilter(sr => !sr.IsDeleted);

        builder.HasOne(sr => sr.UploadedBy)
               .WithMany()
               .HasForeignKey(sr => sr.UploadedById)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(sr => sr.LessonLinks)
               .WithOne(ll => ll.SharedResource)
               .HasForeignKey(ll => ll.SharedResourceId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}

// ─────────────────────────────────────────────────────────────────────────────
// LessonSharedResource  (join table)
// ─────────────────────────────────────────────────────────────────────────────
public class LessonSharedResourceConfiguration : IEntityTypeConfiguration<LessonSharedResource>
{
    public void Configure(EntityTypeBuilder<LessonSharedResource> builder)
    {
        builder.ToTable("lesson_shared_resources");
        builder.HasKey(lsr => lsr.Id);
        builder.Property(lsr => lsr.Id).HasColumnName("id");
        builder.Property(lsr => lsr.LessonId).HasColumnName("lesson_id").IsRequired();
        builder.Property(lsr => lsr.SharedResourceId).HasColumnName("shared_resource_id").IsRequired();
        builder.Property(lsr => lsr.CreatedAt).HasColumnName("created_at").IsRequired();
        builder.Property(lsr => lsr.UpdatedAt).HasColumnName("updated_at");
        builder.Property(lsr => lsr.IsDeleted).HasColumnName("is_deleted").IsRequired();

        builder.HasIndex(lsr => new { lsr.LessonId, lsr.SharedResourceId }).IsUnique();
        builder.HasIndex(lsr => lsr.SharedResourceId);
        builder.HasQueryFilter(lsr => !lsr.IsDeleted);

        builder.HasOne(lsr => lsr.Lesson)
               .WithMany(l => l.SharedResources)
               .HasForeignKey(lsr => lsr.LessonId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(lsr => lsr.SharedResource)
               .WithMany(sr => sr.LessonLinks)
               .HasForeignKey(lsr => lsr.SharedResourceId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}

// ─────────────────────────────────────────────────────────────────────────────
// CourseVersion
// ─────────────────────────────────────────────────────────────────────────────
public class CourseVersionConfiguration : IEntityTypeConfiguration<CourseVersion>
{
    public void Configure(EntityTypeBuilder<CourseVersion> builder)
    {
        builder.ToTable("course_versions");
        builder.HasKey(cv => cv.Id);
        builder.Property(cv => cv.Id).HasColumnName("id");
        builder.Property(cv => cv.CourseId).HasColumnName("course_id").IsRequired();
        builder.Property(cv => cv.VersionNumber).HasColumnName("version_number").IsRequired();
        builder.Property(cv => cv.Snapshot)
               .HasColumnName("snapshot")
               // PostgreSQL: use HasColumnType("jsonb") for indexable JSON
               .HasColumnType("text")
               .IsRequired();
        builder.Property(cv => cv.ChangeNotes).HasColumnName("change_notes").HasMaxLength(2000);
        builder.Property(cv => cv.CreatedById).HasColumnName("created_by_id").IsRequired();
        builder.Property(cv => cv.CreatedAt).HasColumnName("created_at").IsRequired();
        builder.Property(cv => cv.UpdatedAt).HasColumnName("updated_at");
        builder.Property(cv => cv.IsDeleted).HasColumnName("is_deleted").IsRequired();

        // Each version number is unique per course
        builder.HasIndex(cv => new { cv.CourseId, cv.VersionNumber }).IsUnique();
        builder.HasQueryFilter(cv => !cv.IsDeleted);

        builder.HasOne(cv => cv.Course)
               .WithMany(c => c.Versions)
               .HasForeignKey(cv => cv.CourseId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(cv => cv.CreatedBy)
               .WithMany()
               .HasForeignKey(cv => cv.CreatedById)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
