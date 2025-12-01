namespace AuthService.Application.Features.RolePermissionMapping.CreateRolePermissionMapping;

public sealed record CreateRolePermissionMappingCommand(
    Guid RoleId,
    Guid PermissionId,
    bool IsActive = true
) : IRequest<RolePermissionMappingDto>;