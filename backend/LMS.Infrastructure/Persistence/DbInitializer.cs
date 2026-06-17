using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;
using LMS.Domain.Entities;
using LMS.Domain.Enums;

namespace LMS.Infrastructure.Persistence;

public static class DbInitializer
{
    public static async Task SeedAsync(AppDbContext ctx)
    {
        await ctx.Database.MigrateAsync();

        // Seed users only if none exist
        if (await ctx.Users.AnyAsync())
            return;

        var seedDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        var adminId = Guid.Parse("d28b664c-2f3e-45ae-bcd7-205e5d5a2a13");
        var instructorId = Guid.Parse("a1b2c3d4-e5f6-7890-abcd-ef1234567890");
        var managerId = Guid.Parse("b2c3d4e5-f6a7-8901-bcde-f12345678901");
        var student1Id = Guid.Parse("c3d4e5f6-a7b8-9012-cdef-123456789012");
        var student2Id = Guid.Parse("d4e5f6a7-b8c9-0123-defa-234567890123");

        var users = new List<User>
        {
            new User
            {
                Id = adminId,
                FullName = "Admin User",
                Email = "admin@lms.com",
                PasswordHash = HashPassword("Admin@123456"),
                Role = UserRole.Admin,
                AvatarUrl = "https://ui-avatars.com/api/?name=Admin+User&background=6366f1&color=fff",
                IsActive = true,
                IsEmailVerified = true,
                CreatedAt = seedDate
            },
            new User
            {
                Id = instructorId,
                FullName = "Nguyễn Văn Giảng",
                Email = "instructor@lms.com",
                PasswordHash = HashPassword("Instructor@123456"),
                Role = UserRole.Instructor,
                AvatarUrl = "https://ui-avatars.com/api/?name=Nguyen+Van+Giang&background=0ea5e9&color=fff",
                IsActive = true,
                IsEmailVerified = true,
                CreatedAt = seedDate
            },
            new User
            {
                Id = managerId,
                FullName = "Trần Thị Manager",
                Email = "manager@lms.com",
                PasswordHash = HashPassword("Manager@123456"),
                Role = UserRole.Manager,
                AvatarUrl = "https://ui-avatars.com/api/?name=Tran+Thi+Manager&background=f59e0b&color=fff",
                IsActive = true,
                IsEmailVerified = true,
                CreatedAt = seedDate
            },
            new User
            {
                Id = student1Id,
                FullName = "Lê Văn Học",
                Email = "student1@lms.com",
                PasswordHash = HashPassword("Student@123456"),
                Role = UserRole.Student,
                AvatarUrl = "https://ui-avatars.com/api/?name=Le+Van+Hoc&background=22c55e&color=fff",
                IsActive = true,
                IsEmailVerified = true,
                CreatedAt = seedDate
            },
            new User
            {
                Id = student2Id,
                FullName = "Phạm Thị Sinh Viên",
                Email = "student2@lms.com",
                PasswordHash = HashPassword("Student@123456"),
                Role = UserRole.Student,
                AvatarUrl = "https://ui-avatars.com/api/?name=Pham+Thi+Sinh+Vien&background=ec4899&color=fff",
                IsActive = true,
                IsEmailVerified = false,
                CreatedAt = seedDate
            }
        };

        ctx.Users.AddRange(users);

        // Seed UserProfiles
        var profiles = new List<UserProfile>
        {
            new UserProfile
            {
                Id = Guid.NewGuid(), UserId = adminId,
                Bio = "System administrator with full access to all LMS features.",
                PhoneNumber = "0900000001",
                DateOfBirth = new DateTime(1985, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                CreatedAt = seedDate
            },
            new UserProfile
            {
                Id = Guid.NewGuid(), UserId = instructorId,
                Bio = "Giảng viên lập trình web với 10 năm kinh nghiệm.",
                PhoneNumber = "0900000002",
                DateOfBirth = new DateTime(1988, 6, 15, 0, 0, 0, DateTimeKind.Utc),
                CreatedAt = seedDate
            },
            new UserProfile
            {
                Id = Guid.NewGuid(), UserId = student1Id,
                Bio = "Sinh viên năm 3 ngành Công nghệ thông tin.",
                PhoneNumber = "0900000004",
                CreatedAt = seedDate
            }
        };

        ctx.UserProfiles.AddRange(profiles);

        // Seed Categories
        var programmingId = Guid.Parse("0b22b3a6-4b74-4f63-8cf1-21e105307ee4");
        var webId = Guid.Parse("4c7fa1d0-0c38-4a12-96ff-c79d2f0f8f58");
        var dataId = Guid.NewGuid();
        var mobileId = Guid.NewGuid();

        if (!await ctx.Categories.AnyAsync())
        {
            ctx.Categories.AddRange(
                new Category { Id = programmingId, Name = "Lập trình", Slug = "lap-trinh", CreatedAt = seedDate },
                new Category { Id = webId, Name = "Lập trình Web", Slug = "lap-trinh-web", ParentCategoryId = programmingId, CreatedAt = seedDate },
                new Category { Id = dataId, Name = "Data Science", Slug = "data-science", ParentCategoryId = programmingId, CreatedAt = seedDate },
                new Category { Id = mobileId, Name = "Lập trình Mobile", Slug = "lap-trinh-mobile", ParentCategoryId = programmingId, CreatedAt = seedDate }
            );
        }

        // Seed Courses
        var course1Id = Guid.Parse("b98b89bb-c915-4c93-8ff4-7a93f90f5f7a");
        var course2Id = Guid.NewGuid();

        if (!await ctx.Courses.AnyAsync())
        {
            ctx.Courses.AddRange(
                new Course
                {
                    Id = course1Id,
                    Title = "Giới thiệu về Lập trình Web",
                    Slug = "gioi-thieu-ve-lap-trinh-web",
                    Description = "Khóa học nền tảng về xây dựng ứng dụng web hiện đại với HTML, CSS, JavaScript.",
                    ThumbnailUrl = "https://picsum.photos/seed/web/800/450",
                    Price = 299000m,
                    InstructorId = instructorId,
                    CategoryId = webId,
                    Status = CourseStatus.Published,
                    Level = CourseLevel.Beginner,
                    CreatedAt = seedDate
                },
                new Course
                {
                    Id = course2Id,
                    Title = "Angular & .NET Core - Fullstack Development",
                    Slug = "angular-dotnet-core-fullstack",
                    Description = "Xây dựng ứng dụng fullstack chuyên nghiệp với Angular 17 và .NET Core 8.",
                    ThumbnailUrl = "https://picsum.photos/seed/angular/800/450",
                    Price = 599000m,
                    InstructorId = instructorId,
                    CategoryId = webId,
                    Status = CourseStatus.Published,
                    Level = CourseLevel.Intermediate,
                    CreatedAt = seedDate
                }
            );
        }

        // Seed Organization + Department + Classroom
        var orgId = Guid.NewGuid();
        var deptId = Guid.NewGuid();
        var classId = Guid.NewGuid();

        var org = new Organization
        {
            Id = orgId,
            Name = "FPT Software Academy",
            Description = "Học viện đào tạo công nghệ thông tin hàng đầu Việt Nam",
            LogoUrl = "https://ui-avatars.com/api/?name=FPT+Software&background=f97316&color=fff",
            IsActive = true,
            CreatedAt = seedDate
        };

        var dept = new Department
        {
            Id = deptId,
            OrganizationId = orgId,
            Name = "Khoa Công nghệ Thông tin",
            Description = "Đào tạo lập trình viên full-stack",
            CreatedAt = seedDate
        };

        var classroom = new Classroom
        {
            Id = classId,
            DepartmentId = deptId,
            Name = "Lớp SE01 - Software Engineering 2026",
            Code = "SE01-2026",
            Description = "Lớp học kỹ thuật phần mềm khóa 2026",
            IsActive = true,
            CreatedAt = seedDate
        };

        ctx.Organizations.Add(org);
        ctx.Departments.Add(dept);
        ctx.Classrooms.Add(classroom);

        // Add some class members
        ctx.ClassMembers.AddRange(
            new ClassMember
            {
                Id = Guid.NewGuid(), ClassroomId = classId, UserId = student1Id,
                Role = MemberRole.Leader, JoinedAt = seedDate, CreatedAt = seedDate
            },
            new ClassMember
            {
                Id = Guid.NewGuid(), ClassroomId = classId, UserId = student2Id,
                Role = MemberRole.Member, JoinedAt = seedDate, CreatedAt = seedDate
            }
        );

        await ctx.SaveChangesAsync();
    }

    private static string HashPassword(string password)
    {
        using var rng = RandomNumberGenerator.Create();
        var salt = new byte[16];
        rng.GetBytes(salt);
        using var pbkdf2 = new Rfc2898DeriveBytes(password, salt, 100_000, HashAlgorithmName.SHA256);
        var hash = pbkdf2.GetBytes(32);
        return $"{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
    }
}
