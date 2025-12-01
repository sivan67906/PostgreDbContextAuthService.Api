namespace AuthService.Application.Features.RolePermissionMapping.CreateRolePermissionMapping;

/// <summary>
/// Data transfer object for role-permission mapping
/// </summary>
public sealed record RolePermissionMappingDto(
    Guid Id,
    Guid RoleId,
    Guid PermissionId,
    bool IsActive,
    DateTime CreatedAt,
    DateTime? UpdatedAt
);