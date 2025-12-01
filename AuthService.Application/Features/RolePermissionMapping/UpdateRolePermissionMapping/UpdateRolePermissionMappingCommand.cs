using AuthService.Application.Features.RolePermissionMapping.CreateRolePermissionMapping;

namespace AuthService.Application.Features.RolePermissionMapping.UpdateRolePermissionMapping;

/// <summary>
/// Command to update an existing role-permission mapping
/// </summary>
public sealed record UpdateRolePermissionMappingCommand(
    Guid Id,
    Guid RoleId,
    Guid PermissionId,
    bool IsActive = true
) : IRequest<RolePermissionMappingDto>;