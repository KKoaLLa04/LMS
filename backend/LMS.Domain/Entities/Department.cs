namespace LMS.Domain.Entities;

public class Department : BaseEntity
{
    public Guid OrganizationId { get; set; }
    public Organization Organization { get; set; } = null!;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }

    public ICollection<Classroom> Classrooms { get; set; } = [];
}
