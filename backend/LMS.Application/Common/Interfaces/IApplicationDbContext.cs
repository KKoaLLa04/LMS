using Microsoft.EntityFrameworkCore;
using LMS.Domain.Entities;

namespace LMS.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<User> Users { get; }
    DbSet<UserProfile> UserProfiles { get; }
    DbSet<RefreshToken> RefreshTokens { get; }
    DbSet<OAuthAccount> OAuthAccounts { get; }
    DbSet<Organization> Organizations { get; }
    DbSet<Department> Departments { get; }
    DbSet<Classroom> Classrooms { get; }
    DbSet<ClassMember> ClassMembers { get; }
    DbSet<Course> Courses { get; }
    DbSet<Section> Sections { get; }
    DbSet<Lesson> Lessons { get; }
    DbSet<Enrollment> Enrollments { get; }
    DbSet<LessonProgress> LessonProgresses { get; }
    DbSet<LessonPrerequisite> LessonPrerequisites { get; }
    DbSet<SharedResource> SharedResources { get; }
    DbSet<LessonSharedResource> LessonSharedResources { get; }
    DbSet<CourseVersion> CourseVersions { get; }
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
