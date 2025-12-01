using Microsoft.AspNetCore.Identity;

namespace AuthService.Domain.Entities;
public class ApplicationRole : IdentityRole<Guid>
{
    public string? Description { get; set; }
    public Guid? DepartmentId { get; set; }
    // Navigation properties
    public Department? Department { get; set; }
    public ICollection<RolePermissionMapping> RolePermissions { get; init; } = [];
    public ICollection<UserRoleMapping> UserRoleMappings { get; init; } = [];
    public ICollection<RoleDepartmentMapping> RoleDepartmentMappings { get; init; } = [];
    public ICollection<RoleHierarchy> ParentRoleHierarchies { get; init; } = [];
    public ICollection<RoleHierarchy> ChildRoleHierarchies { get; init; } = [];
}
