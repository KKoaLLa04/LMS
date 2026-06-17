using System.ComponentModel.DataAnnotations.Schema;
using LMS.Domain.Enums;

namespace LMS.Domain.Entities;

public class Course : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string ThumbnailUrl { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public Guid InstructorId { get; set; }
    public Guid CategoryId { get; set; }
    public CourseStatus Status { get; set; } = CourseStatus.Draft;
    public CourseLevel Level { get; set; } = CourseLevel.Beginner;

    [NotMapped]
    public bool IsPublished
    {
        get => Status == CourseStatus.Published;
        set => Status = value ? CourseStatus.Published : CourseStatus.Draft;
    }

    public User Instructor { get; set; } = null!;
    public Category Category { get; set; } = null!;
    public ICollection<Section> Sections { get; set; } = [];
    public ICollection<Enrollment> Enrollments { get; set; } = [];
    public ICollection<Order> Orders { get; set; } = [];
    public ICollection<LiveSession> LiveSessions { get; set; } = [];
    public ICollection<CourseVersion> Versions { get; set; } = [];
}
