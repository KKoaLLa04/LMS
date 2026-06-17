namespace LMS.Domain.Entities;

public class Classroom : BaseEntity
{
    public Guid? DepartmentId { get; set; }
    public Department? Department { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Code { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<ClassMember> Members { get; set; } = [];
}
